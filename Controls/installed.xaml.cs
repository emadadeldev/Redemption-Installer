using System.Threading.Tasks;
using System;
using System.Windows.Controls;
using System.IO;
using System.Diagnostics;
using System.Windows;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class installed : UserControl
    {
        public installed()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            string filePath = System.IO.Path.Combine(
                 AppDomain.CurrentDomain.BaseDirectory,
                 "lml/RT/Subtitles/install.xml"
             );

            if (File.Exists(filePath))
            {
                _lmlMods.SelectedIndex = 1;
            }
        }

        public void ApplyLML()
        {
            switch (_lmlMods.SelectedIndex)
            { 
                case 0:
                    DisableLML();
                    Debug.WriteLine("تم تعطيل المودات");
                    break;
                case 1:
                    EnableLML();
                    Debug.WriteLine("تم تفعيل المودات");
                    break;
            }
        }

        public void DisableLML()
        {
            string folderPath = AppDomain.CurrentDomain.BaseDirectory;

            Task.Run(() =>
            {
                string[] files = new string[]
                {
                    "dinput8.dll",
                    "ModManager.Core.dll",
                    "ModManager.NativeInterop.dll",
                    "NLog.dll",
                    "ScriptHookRDR2.dll",
                    "vfs.asi"
                };

                foreach (var fileName in files)
                {
                    string filePath = System.IO.Path.Combine(folderPath, fileName);

                    if (File.Exists(filePath))
                    {
                        string newFilePath = System.IO.Path.Combine(
                            folderPath,
                            System.IO.Path.GetFileNameWithoutExtension(fileName) +
                            "_backup" +
                            System.IO.Path.GetExtension(fileName)
                        );

                        try
                        {
                            if (File.Exists(newFilePath))
                                File.Delete(newFilePath);

                            File.Move(filePath, newFilePath);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"حدث خطأ مع الملف {fileName}: {ex.Message}");
                        }
                    }
                }
            });
        }

        private void EnableLML()
        {
            string folderPath = AppDomain.CurrentDomain.BaseDirectory;

            Task.Run(() =>
            {
                string[] files = new string[]
                {
                    "dinput8.dll",
                    "ModManager.Core.dll",
                    "ModManager.NativeInterop.dll",
                    "NLog.dll",
                    "ScriptHookRDR2.dll",
                    "vfs.asi"
                };

                foreach (var fileName in files)
                {
                    string backupFilePath = System.IO.Path.Combine(
                        folderPath,
                        System.IO.Path.GetFileNameWithoutExtension(fileName) + "_backup" + System.IO.Path.GetExtension(fileName)
                    );

                    string originalFilePath = System.IO.Path.Combine(folderPath, fileName);

                    if (File.Exists(backupFilePath))
                    {
                        try
                        {
                            if (File.Exists(originalFilePath))
                                File.Delete(originalFilePath);

                            File.Move(backupFilePath, originalFilePath);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"حدث خطأ مع الملف {fileName}: {ex.Message}");
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"{fileName} موجود بالفعل، لا حاجة لإعادة التسمية");
                    }
                }
            });
        }
    }
}
