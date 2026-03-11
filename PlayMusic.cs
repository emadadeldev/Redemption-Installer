using System.IO;
using System.Reflection;
using System.Windows.Media;
using System;

public static class PlayMusic
{
    private static MediaPlayer player;
    private static bool isMuted = false; // حالة الميوت

    public static void Play(string resourceName, bool loop = true, double volume = 0.4)
    {
        if (player == null)
            player = new MediaPlayer();

        string tempPath = Path.Combine(Path.GetTempPath(), resourceName);

        if (!File.Exists(tempPath))
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(
                "EmadAdel.RedemptionTeam.assets." + resourceName))
            {
                if (stream == null)
                    throw new Exception("Resource not found: " + resourceName);

                using (FileStream fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                {
                    stream.CopyTo(fs);
                }
            }
        }

        player.Open(new Uri(tempPath, UriKind.Absolute));

        // إذا كان الصوت مكتوم، خلي الصوت 0، وإلا خلي الـvolume
        player.Volume = isMuted ? 0 : Clamp(volume);

        if (loop)
        {
            player.MediaEnded -= Loop;
            player.MediaEnded += Loop;
        }

        player.Play();
    }

    private static void Loop(object sender, EventArgs e)
    {
        player.Position = TimeSpan.Zero;
        player.Play();
    }

    private static double Clamp(double v) => Math.Max(0, Math.Min(1, v));

    // دوال الميوت
    public static void Mute()
    {
        isMuted = true;
        if (player != null)
            player.Volume = 0;
    }

    public static void Unmute(double volume = 0.4)
    {
        isMuted = false;
        if (player != null)
            player.Volume = Clamp(volume);
    }
}