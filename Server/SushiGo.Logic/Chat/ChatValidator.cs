using System.Linq;

namespace SushiGo.Logic.Chat
{
    public static class ChatValidator
    {
        public static bool IsValidMessage(string message)
        {
            return !string.IsNullOrWhiteSpace(message)
                && message.Length <= ChatRules.MaxMessageLength
                && !message.Any(char.IsControl);
        }
    }
}
