using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace EmadAdel.RedemptionTeam.Installer
{
    public static class Api
    {
        private const string apiUrl =
            "https://emadadeldev.gitlab.io/rtea/api.json";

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

        public static List<Dictionary<string, object>> GameData { get; private set; }

        public static bool IsDataLoaded { get; private set; }

        public static DateTime LastFetchTime { get; private set; }

        public static string SelectedGameVersion { get; set; }

        // ========================
        // Fetch API Data
        // ========================

        public static async Task FetchApiAsync(bool forceRefresh = false)
        {
            if (IsDataLoaded && !forceRefresh)
                return;

            try
            {
                OnFetchStarted?.Invoke();

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd(
                        "RTEA Installer"
                    );

                    client.Timeout = TimeSpan.FromSeconds(30);

                    string json =
                        await client.GetStringAsync(apiUrl);

                    JavaScriptSerializer serializer =
                        new JavaScriptSerializer();

                    serializer.MaxJsonLength = int.MaxValue;

                    Dictionary<string, object> root =
                        serializer.Deserialize<Dictionary<string, object>>(json);

                    // ========================
                    // General API Data
                    // ========================

                    ApiData = new Dictionary<string, string>
                    {
                        ["_InstallerVersion"] =
                            GetJsonValue(root, "_InstallerVersion"),

                        ["_DownloadLink"] =
                            GetJsonValue(root, "_DownloadLink"),

                        ["_changlog"] =
                            GetJsonValue(root, "_changlog"),

                        ["_howtolog"] =
                            GetJsonValue(root, "_howtolog"),

                        ["_rockstarnote"] =
                            GetJsonValue(root, "_rockstarnote"),

                        ["_lmlVer"] =
                            GetJsonValue(root, "_lmlVer"),

                        ["_dmca"] =
                            GetJsonValue(root, "_dmca")
                    };

                    // ========================
                    // Game Data
                    // ========================

                    object gamesObject;

                    if (!root.TryGetValue(
                        "game",
                        out gamesObject
                    ))
                    {
                        throw new Exception(
                            "game section not found in api.json."
                        );
                    }

                    ArrayList games =
                        gamesObject as ArrayList;

                    if (games == null)
                    {
                        throw new Exception(
                            "game section is invalid."
                        );
                    }

                    GameData =
                        new List<Dictionary<string, object>>();

                    foreach (object gameObject in games)
                    {
                        Dictionary<string, object> game =
                            gameObject
                            as Dictionary<string, object>;

                        if (game != null)
                        {
                            GameData.Add(game);
                        }
                    }

                    // ========================
                    // Mark as Loaded
                    // ========================

                    IsDataLoaded = true;
                    LastFetchTime = DateTime.Now;

                    OnFetchCompleted?.Invoke();
                }
            }
            catch (Exception ex)
            {
                IsDataLoaded = false;

                OnFetchFailed?.Invoke(ex.Message);
            }
        }

        // ========================
        // Helper
        // ========================

        private static string GetJsonValue(
            Dictionary<string, object> data,
            string key
        )
        {
            if (data == null)
                return "";

            object value;

            if (data.TryGetValue(key, out value) &&
                value != null)
            {
                return value.ToString();
            }

            return "";
        }

        // ========================
        // Ensure Data is Loaded
        // ========================

        private static void EnsureDataLoaded()
        {
            if (!IsDataLoaded || ApiData == null)
            {
                throw new InvalidOperationException(
                    "API data has not been loaded yet. Call FetchApiAsync() first"
                );
            }
        }

        // ========================
        // Get General API Value
        // ========================

        public static string GetApi(string key)
        {
            EnsureDataLoaded();

            string value;

            if (ApiData.TryGetValue(key, out value))
                return value;

            throw new KeyNotFoundException(
                "'" + key + "' was not found in api.json"
            );
        }

        // ========================
        // Get General API Value with Default
        // ========================

        public static string GetApi(
            string key,
            string defaultValue
        )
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
            string key
        )
        {
            EnsureDataLoaded();

            if (GameData == null)
            {
                throw new InvalidOperationException(
                    "Game data has not been loaded"
                );
            }

            foreach (Dictionary<string, object> game in GameData)
            {
                string version =
                    GetJsonValue(game, "version");

                if (version == gameVersion)
                {
                    object dataObject;

                    if (!game.TryGetValue(
                        "data",
                        out dataObject
                    ))
                    {
                        throw new KeyNotFoundException(
                            "Data not found for game version '" +
                            gameVersion + "'."
                        );
                    }

                    Dictionary<string, object> data =
                        dataObject
                        as Dictionary<string, object>;

                    if (data == null)
                    {
                        throw new KeyNotFoundException(
                            "Invalid data for game version '" +
                            gameVersion + "'."
                        );
                    }

                    object value;

                    if (data.TryGetValue(
                        key,
                        out value
                    ) &&
                    value != null)
                    {
                        return value.ToString();
                    }

                    throw new KeyNotFoundException(
                        "'" + key +
                        "' was not found for game version '" +
                        gameVersion + "'."
                    );
                }
            }

            throw new KeyNotFoundException(
                "Game version '" +
                gameVersion +
                "' was not found in api.json."
            );
        }

        // ========================
        // Get Game API Value with Default
        // ========================

        public static string GetGameApi(
            string gameVersion,
            string key,
            string defaultValue
        )
        {
            try
            {
                return GetGameApi(
                    gameVersion,
                    key
                );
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
            string gameVersion
        )
        {
            if (!IsDataLoaded || GameData == null)
                return false;

            foreach (Dictionary<string, object> game in GameData)
            {
                string version =
                    GetJsonValue(game, "version");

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

            List<string> versions =
                new List<string>();

            foreach (Dictionary<string, object> game in GameData)
            {
                string version =
                    GetJsonValue(game, "version");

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

        public static Dictionary<string, object> GetGameData(
            string gameVersion
        )
        {
            EnsureDataLoaded();

            if (GameData != null)
            {
                foreach (Dictionary<string, object> game in GameData)
                {
                    string version =
                        GetJsonValue(game, "version");

                    if (version == gameVersion)
                        return game;
                }
            }

            throw new KeyNotFoundException(
                "Game version '" +
                gameVersion +
                "' was not found in api.json."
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
                    InstallerVersion =
                        GetApi("_InstallerVersion", ""),

                    DownloadLink =
                        GetApi("_DownloadLink", ""),

                    Changelog =
                        GetApi("_changlog", ""),

                    LmlVersion =
                        GetApi("_lmlVer", "")
                };
            }
            catch
            {
                return null;
            }
        }
    }

    // ========================
    // Version Info
    // ========================

    public class VersionInfo
    {
        public string InstallerVersion { get; set; }

        public string DownloadLink { get; set; }

        public string Changelog { get; set; }

        public string LmlVersion { get; set; }

        public bool IsValid
        {
            get
            {
                return
                    !string.IsNullOrEmpty(InstallerVersion) &&
                    !string.IsNullOrEmpty(DownloadLink);
            }
        }
    }
}