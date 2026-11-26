using System.Security.Cryptography;
using System.Text;

namespace SushiGo.Logic.Lobbies
{
    public static class RoomCodeGenerator
    {
        private const string AllowedCharacters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        private static readonly int MaxByteValue = 256 - (256 % AllowedCharacters.Length);

        private static readonly RandomNumberGenerator generator = RandomNumberGenerator.Create();

        public static string GenerateCode()
        {
            StringBuilder code = new StringBuilder(GameRules.RoomCodeLength);
            byte[] randomByte = new byte[1];

            while(code.Length < GameRules.RoomCodeLength)
            {
                generator.GetBytes(randomByte);

                if (randomByte[0] < MaxByteValue)
                {
                    code.Append(AllowedCharacters[randomByte[0] % AllowedCharacters.Length]);
                }
            }

            return code.ToString();
        }
    }
}