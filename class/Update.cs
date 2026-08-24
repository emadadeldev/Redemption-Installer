using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using EmadAdel.RedemptionTeam.Installer.Helpers;
using Newtonsoft.Json.Linq;

namespace EmadAdel.RedemptionTeam.Installer
{
    internal class Update
    {
        public static Dictionary<string, string> ApiData { get; private set; }

        public static List<JObject> GameData { get; private set; }

        public static async Task FetchApiAsync()
        {
            const string apiUrl =
                "https://raw.githubusercontent.com/emadadeldev/rtea/refs/heads/main/api.json";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "RTEA Installer"
                );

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
            }
        }

        // ========================
        // Get General API Value
        // ========================

        public static string GetApi(string key)
        {
            if (ApiData == null)
            {
                throw new InvalidOperationException(
                    "API has not been loaded yet."
                );
            }

            if (ApiData.TryGetValue(key, out string value))
                return value;

            throw new KeyNotFoundException(
                $"'{key}' was not found in api.json."
            );
        }

        // ========================
        // Get Game API Value
        // ========================

        public static string GetGameApi(
            string gameVersion,
            string key)
        {
            if (GameData == null)
            {
                throw new InvalidOperationException(
                    "Game API has not been loaded yet."
                );
            }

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
        // Check Game Version
        // ========================

        public static bool IsGameVersionSupported(
            string gameVersion)
        {
            if (GameData == null)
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
        // Check Installer Update
        // ========================

        public async Task<bool> CheckAndRunUpdaterAsync()
        {
            try
            {
                string currentVersion =
                    OptionsHelper.GetProgramVersion();

                // Fetch API from GitHub
                await FetchApiAsync();

                // Get latest Installer version
                string latestVersion =
                    GetApi("_InstallerVersion");

                if (string.IsNullOrWhiteSpace(latestVersion) ||
                    latestVersion.Equals(
                        "1998",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!currentVersion.Equals(
                        latestVersion,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء التحقق من التحديث\n" +
                    ex.Message +
                    "\nقم بارسال هذا الرسالة للمطور لمعرفة سبب المشكلة",
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return false;
            }
        }
    }
}