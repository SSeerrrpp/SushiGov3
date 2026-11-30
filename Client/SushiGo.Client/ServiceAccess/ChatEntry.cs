namespace SushiGo.Client.ServiceAccess
{
    public class ChatEntry
    {
        public ChatEntry(string username, string message)
        {
            Username = username;
            Message = message;
        }

        public string Username { get; }

        public string Message { get; }
    }
}
