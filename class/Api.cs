using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace EmadAdel.RedemptionTeam.Installer
{
    public static class Api
    {
        // ========================
        // Events
        // ========================
        public static event Action OnFetchStarted;
        public static event Action OnFetchCompleted;
        public static event Action<string> OnFetchFailed;

        // ========================
        // Public Properties
        // ========================
        public static Dictionary<string, string> ApiData { get; private set; }
        public static List<JObject> GameData { get; private set; }
        public static bool IsDataLoaded { get; private set; } = false;
        public static DateTime LastFetchTime { get; private set; }

        // ========================
        // Fetch API Data (Once)
        // ========================
        public static async Task FetchApiAsync(bool forceRefresh = false)
        {
            // If data is already loaded and no force refresh, return
            if (IsDataLoaded && !forceRefresh)
            {
                return;
            }

            try
            {
                // Trigger event: fetching started
                OnFetchStarted?.Invoke();

                const string apiUrl =
                    "https://raw.githubusercontent.com/emadadeldev/rtea/refs/heads/main/api.json";

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd(
                        "RTEA Installer"
                    );
                    client.Timeout = TimeSpan.FromSeconds(30);

                    string json = await client.GetStringAsync(apiUrl);
                    JObject root = JObject.Parse(json);

                    // ========================
                    // General API Data
                    // ========================

                    ApiData = new Dictionary<string, string>();

                    ApiData["_InstallerVersion"] =
                        root["_InstallerVersion"]?.ToString() ?? "";

                    ApiData["_DownloadLink"] =
                        root["_DownloadLink"]?.ToString() ?? "";

                    ApiData["_changlog"] =
                        root["_changlog"]?.ToString() ?? "";

                    ApiData["_howtolog"] =
                        root["_howtolog"]?.ToString() ?? "";

                    ApiData["_lmlVer"] =
                        root["_lmlVer"]?.ToString() ?? "";

                    // ========================
                    // Game Data
                    // ========================

                    JArray games = root["game"] as JArray;

                    if (games == null)
                    {
                        throw new Exception(
                            "game section not found in api.json."
                        );
                    }

                    GameData = new List<JObject>();

                    foreach (JObject game in games)
                    {
                        GameData.Add(game);
                    }

                    // Mark as loaded
                    IsDataLoaded = true;
                    LastFetchTime = DateTime.Now;

                    // Trigger event: fetching completed successfully
                    OnFetchCompleted?.Invoke();
                }
            }
            catch (Exception ex)
            {
                // Trigger event: fetching failed
                OnFetchFailed?.Invoke(ex.Message);

                // If data was previously loaded, keep it
                if (!IsDataLoaded)
                {
                    throw new Exception($"Failed to load API data: {ex.Message}", ex);
                }
                // Otherwise, just log and continue with old data
                System.Diagnostics.Debug.WriteLine($"API refresh failed: {ex.Message}");
            }
        }

        // ========================
        // Ensure Data is Loaded
        // ========================
        private static void EnsureDataLoaded()
        {
            if (!IsDataLoaded || ApiData == null)
            {
                throw new InvalidOperationException(
                    "API data has not been loaded yet. Call FetchApiAsync() first."
                );
            }
        }

        // ========================
        // Get General API Value
        // ========================
        public static string GetApi(string key)
        {
            EnsureDataLoaded();

            if (ApiData.TryGetValue(key, out string value))
                return value;

            throw new KeyNotFoundException(
                $"'{key}' was not found in api.json."
            );
        }

        // ========================
        // Get General API Value with Default
        // ========================
        public static string GetApi(string key, string defaultValue)
        {
            try
            {
                return GetApi(key);
            }
            catch
            {
                return defaultValue;
            }
        }

        // ========================
        // Get Game API Value
        // ========================
        public static string GetGameApi(
            string gameVersion,
            string key)
        {
            EnsureDataLoaded();

            foreach (JObject game in GameData)
            {
                string version =
                    game["version"]?.ToString();

                if (version == gameVersion)
                {
                    JObject data =
                        game["data"] as JObject;

                    if (data == null)
                    {
                        throw new KeyNotFoundException(
                            $"Data not found for game version '{gameVersion}'."
                        );
                    }

                    JToken value = data[key];

                    if (value != null)
                        return value.ToString();

                    throw new KeyNotFoundException(
                        $"'{key}' was not found for game version '{gameVersion}'."
                    );
                }
            }

            throw new KeyNotFoundException(
                $"Game version '{gameVersion}' was not found in api.json."
            );
        }

        // ========================
        // Get Game API Value with Default
        // ========================
        public static string GetGameApi(
            string gameVersion,
            string key,
            string defaultValue)
        {
            try
            {
                return GetGameApi(gameVersion, key);
            }
            catch
            {
                return defaultValue;
            }
        }

        // ========================
        // Check Game Version
        // ========================
        public static bool IsGameVersionSupported(
            string gameVersion)
        {
            if (!IsDataLoaded || GameData == null)
                return false;

            foreach (JObject game in GameData)
            {
                string version =
                    game["version"]?.ToString();

                if (version == gameVersion)
                    return true;
            }

            return false;
        }

        // ========================
        // Get All Supported Versions
        // ========================
        public static List<string> GetSupportedVersions()
        {
            if (!IsDataLoaded || GameData == null)
                return new List<string>();

            var versions = new List<string>();
            foreach (JObject game in GameData)
            {
                string version = game["version"]?.ToString();
                if (!string.IsNullOrEmpty(version))
                {
                    versions.Add(version);
                }
            }
            return versions;
        }

        // ========================
        // Get Game Data Object
        // ========================
        public static JObject GetGameData(string gameVersion)
        {
            EnsureDataLoaded();

            foreach (JObject game in GameData)
            {
                string version = game["version"]?.ToString();
                if (version == gameVersion)
                {
                    return game;
                }
            }

            throw new KeyNotFoundException(
                $"Game version '{gameVersion}' was not found in api.json."
            );
        }

        // ========================
        // Get Latest Version Info
        // ========================
        public static VersionInfo GetLatestVersionInfo()
        {
            try
            {
                EnsureDataLoaded();

                return new VersionInfo
                {
                    InstallerVersion = GetApi("_InstallerVersion", ""),
                    DownloadLink = GetApi("_DownloadLink", ""),
                    Changelog = GetApi("_changlog", ""),
                    LmlVersion = GetApi("_lmlVer", "")
                };
            }
            catch
            {
                return null;
            }
        }

        // ========================
        // Helper Method: Get Game Info String
        // ========================
        public static string GetGameInfoString(string gameVersion)
        {
            try
            {
                if (!IsGameVersionSupported(gameVersion))
                    return $"Game version '{gameVersion}' is not supported.";

                JObject game = GetGameData(gameVersion);
                string title = game["title"]?.ToString() ?? gameVersion;
                string description = game["description"]?.ToString() ?? "";

                return $"Game: {title}\nDescription: {description}";
            }
            catch
            {
                return $"Game version '{gameVersion}' not found.";
            }
        }

        // ========================
        // Reset Data (for testing)
        // ========================
        public static void ResetData()
        {
            ApiData = null;
            GameData = null;
            IsDataLoaded = false;
            LastFetchTime = DateTime.MinValue;
        }
    }

    public class VersionInfo
    {
        public string InstallerVersion { get; set; }
        public string DownloadLink { get; set; }
        public string Changelog { get; set; }
        public string LmlVersion { get; set; }

        public bool IsValid =>
            !string.IsNullOrEmpty(InstallerVersion) &&
            !string.IsNullOrEmpty(DownloadLink);
    }
}