using System;
using System.Text;

namespace SushiGo.Logic
{
    public static class RoomCodeGenerator
    {
        private const string AllowedCharacters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        private static readonly Random random = new Random();

        private static readonly object randomLock = new object();

        public static string GenerateCode()
        {
            StringBuilder code = new StringBuilder(GameRules.RoomCodeLength);

            lock (randomLock)
            {
                for (int i = 0; i < GameRules.RoomCodeLength; i++)
                {
                    int characterIndex = random.Next(AllowedCharacters.Length);
                    code.Append(AllowedCharacters[characterIndex]);
                }
            }

            return code.ToString();
        }
    }
}