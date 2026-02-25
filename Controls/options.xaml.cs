using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using Installer.Helpers;

namespace Installer.Controls
{
    public partial class options : UserControl
    {
        public options()
        {
            InitializeComponent();
        }

        public bool ApplyOptions_Click()
        {
            string localXmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/Subtitles/install.xml");
            int fontIndex = _subtitlesfont.SelectedIndex;
            int colorIndex = _subtitlesColor.SelectedIndex;
            int SubBoxIndex = _subBox.SelectedIndex;

            var fontMap = new Dictionary<int, string>
    {
        { 0, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/fonts/arial") },
        { 1, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/fonts/opensans") },
    };

            var colorMap = new Dictionary<int, string>
    {
        { 0, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/colors/") },
        { 1, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/nocolors/") },
    };

            string destFontDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/subtitles/");
            string destColorDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/subtitles/");

            if (fontMap.ContainsKey(fontIndex))
            {
                Helper.CopyFolder(fontMap[fontIndex], destFontDir);
            }

            if (colorMap.ContainsKey(colorIndex))
            {
                Helper.CopyFolder(colorMap[colorIndex], destColorDir);
            }

            Helper.RenameSubtitle(SubBoxIndex);

            Helper.SaveUserSettingsToXml(
                localXmlPath,
                fontIndex,           
                colorIndex,          
                SubBoxIndex    
            );

            return true;
        }
    }
}