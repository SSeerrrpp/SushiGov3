using System;

namespace SushiGo.Client.ServiceAccess
{
    public static class Session
    {
        public static Guid SessionToken { get; private set; }

        public static string Username { get; private set; }

        public static void Start(Guid sessionToken, string username)
        {
            SessionToken = sessionToken;
            Username = username;
        }
    }
}
