using System;

namespace SushiGov3.ServiceAccess
{
    public static class SessionStore
    {
        public static Guid SessionToken { get; private set; }

        public static string Username { get; private set; }

        public static void Start(Guid sessionToken, string username)
        {
            SessionToken = sessionToken;
            Username = username;
        }

        public static void Clear()
        {
            SessionToken = Guid.Empty;
            Username = null;
        }
    }
}
