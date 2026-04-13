using System;

namespace CyberBot
{
    public static class AudioHelper
    {
        public static void PlayGreeting()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [Welcome to the Cybersecurity Awareness Bot!]");
            Console.ResetColor();
        }
    }
}