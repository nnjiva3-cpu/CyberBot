using System;
using System.Threading;

namespace CyberBot
{
    public static class Display
    {
        public static void ShowLogo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ======================================");
            Console.WriteLine("    CYBER BOT - Cybersecurity Awareness  ");
            Console.WriteLine("  ======================================");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Helping you stay safe in the digital world");
            Console.WriteLine("  ==========================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void ShowDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ----------------------------------------------------------");
            Console.ResetColor();
        }

        public static void ShowSectionHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  [ " + title + " ]");
            Console.ResetColor();
        }

        public static void TypeText(string text, ConsoleColor color = ConsoleColor.White, int delay = 30)
        {
            Console.ForegroundColor = color;
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
            Console.ResetColor();
        }

        public static void BotSay(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  CyberBot: ");
            Console.ResetColor();
            TypeText(message, ConsoleColor.White, 20);
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  ERROR: " + message);
            Console.ResetColor();
        }

        public static void ShowPrompt(string userName)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("  " + userName + ": ");
            Console.ResetColor();
        }
    }
}