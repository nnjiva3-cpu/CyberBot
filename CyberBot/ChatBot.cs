using System;

namespace CyberBot
{
    public class ChatBot
    {
        private string _userName;
        private ResponseEngine _engine;

        public void Start()
        {
            GetUserName();
            Display.ShowDivider();
            Display.BotSay($"Welcome, {_userName}! 🎉 I'm CyberBot, your personal cybersecurity guide.");
            Display.BotSay("Type 'help' to see what topics I can assist you with, or 'exit' to quit.");
            Display.ShowDivider();
            RunLoop();
        }

        private void GetUserName()
        {
            Display.ShowSectionHeader("Getting Started");
            Display.BotSay("Hello! Before we begin, what's your name?");

            string name = "";
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("  👤 Your name: ");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Display.ShowError("Name cannot be empty. Please enter your name.");
                }
            }

            _userName = name.Trim();
            _engine = new ResponseEngine(_userName);
        }

        private void RunLoop()
        {
            while (true)
            {
                Display.ShowPrompt(_userName);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Display.ShowError("Input cannot be empty. Please type something!");
                    continue;
                }

                string response = _engine.GetResponse(input);

                if (response == "GOODBYE")
                {
                    Display.ShowDivider();
                    Display.BotSay($"Goodbye, {_userName}! Stay safe online. 🔐");
                    Display.ShowDivider();
                    Console.WriteLine();
                    break;
                }

                Console.WriteLine();
                Display.BotSay(response);
                Console.WriteLine();
                Display.ShowDivider();
            }
        }
    }
}
