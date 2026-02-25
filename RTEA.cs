using System;
using System.Collections.Generic;
using System.IO;

namespace Installer
{
    internal class RTEA
    {
        private readonly string iniPath;

        public RTEA()
        {
            iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RTEA.ini");
        }

        public void SaveUserSettings(int subBox, int font, int subColor)
        {
            try
            {
                var lines = new List<string>
                {
                    "# ===================================",
                    "# RDR2 Redemption Team v5.0",
                    "# Coding Emad Adel",
                    "# ===================================",
                    "# User Options",
                    $"Font = {font}",
                    $"SubBox = {subBox}",
                    $"SubColor = {subColor}"
                }; ;

                File.WriteAllLines(iniPath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating RTEA.ini: " + ex.Message);
            }
        }
    }
}