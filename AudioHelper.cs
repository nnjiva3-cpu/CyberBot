using System;
using System.Diagnostics;
using System.IO;

namespace CyberBot
{
    public static class AudioHelper
    {
        public static void PlayGreeting()
        {
            try
            {
                string audioPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

                if (File.Exists(audioPath))
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = audioPath,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                    System.Threading.Thread.Sleep(4000);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("  [Audio file not found]");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  [Could not play audio: {ex.Message}]");
                Console.ResetColor();
            }
        }
    }
}
