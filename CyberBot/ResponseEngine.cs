using System;

namespace CyberBot
{
    public class ResponseEngine
    {
        private string _userName;

        public ResponseEngine(string userName)
        {
            _userName = userName;
        }

        public string GetResponse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            string lower = input.ToLower().Trim();

            if (lower.Contains("how are you"))
                return $"I'm running at full security capacity, {_userName}! 😄 Ready to help you stay safe online.";

            if (lower.Contains("your purpose") || lower.Contains("what do you do"))
                return $"My purpose is to educate you on cybersecurity, {_userName}. I can help with topics like password safety, phishing, and safe browsing!";

            if (lower.Contains("what can i ask") || lower.Contains("help"))
                return "You can ask me about:\n" +
                       "  • Password safety\n" +
                       "  • Phishing attacks\n" +
                       "  • Safe browsing\n" +
                       "  • Two-factor authentication\n" +
                       "  • Malware & viruses\n" +
                       "  • Social engineering";

            if (lower.Contains("hello") || lower.Contains("hi") || lower.Contains("hey"))
                return $"Hey there, {_userName}! 👋 How can I help you stay cyber-safe today?";

            if (lower.Contains("password"))
                return "🔑 Password Safety Tips:\n" +
                       "  • Use at least 12 characters\n" +
                       "  • Mix uppercase, lowercase, numbers, and symbols\n" +
                       "  • Never reuse passwords across sites\n" +
                       "  • Use a password manager like Bitwarden or LastPass\n" +
                       "  • Avoid using personal info (birthdays, names)";

            if (lower.Contains("phishing") || lower.Contains("phish"))
                return "🎣 Phishing Awareness:\n" +
                       "  • Phishing is when attackers trick you into revealing sensitive info\n" +
                       "  • Check the sender's email address carefully\n" +
                       "  • Don't click suspicious links — hover to preview the URL first\n" +
                       "  • Legitimate companies never ask for passwords via email\n" +
                       "  • When in doubt, go directly to the website instead of clicking links";

            if (lower.Contains("browsing") || lower.Contains("safe browsing") || lower.Contains("internet"))
                return "🌐 Safe Browsing Tips:\n" +
                       "  • Always look for HTTPS (🔒) in the URL bar\n" +
                       "  • Avoid using public Wi-Fi for sensitive tasks\n" +
                       "  • Use a VPN when on public networks\n" +
                       "  • Keep your browser and extensions up to date\n" +
                       "  • Use an ad blocker to reduce malicious ads";

            if (lower.Contains("two-factor") || lower.Contains("2fa") || lower.Contains("two factor") || lower.Contains("authentication"))
                return "🔐 Two-Factor Authentication (2FA):\n" +
                       "  • 2FA adds an extra layer of security beyond your password\n" +
                       "  • Even if your password is stolen, 2FA protects your account\n" +
                       "  • Use an authenticator app (Google Authenticator, Authy) over SMS\n" +
                       "  • Enable 2FA on all important accounts (email, banking, social media)";

            if (lower.Contains("malware") || lower.Contains("virus") || lower.Contains("ransomware"))
                return "🦠 Malware & Viruses:\n" +
                       "  • Install reputable antivirus software and keep it updated\n" +
                       "  • Don't download software from untrusted sources\n" +
                       "  • Be cautious with email attachments — even from known contacts\n" +
                       "  • Ransomware encrypts your files and demands payment — back up your data!\n" +
                       "  • Regularly update your OS and applications to patch vulnerabilities";

            if (lower.Contains("social engineering") || lower.Contains("scam"))
                return "🎭 Social Engineering:\n" +
                       "  • Attackers manipulate people into revealing confidential information\n" +
                       "  • Be suspicious of unsolicited calls or emails asking for personal info\n" +
                       "  • Verify the identity of anyone requesting sensitive data\n" +
                       "  • Don't feel pressured — scammers often create urgency ('Act now!')";

            if (lower == "exit" || lower == "quit" || lower == "bye")
                return "GOODBYE";

            return $"I didn't quite understand that, {_userName}. Could you rephrase? 🤔\n" +
                   "  Try asking about: passwords, phishing, safe browsing, 2FA, malware, or social engineering.\n" +
                   "  Type 'help' to see all topics.";
        }
    }
}