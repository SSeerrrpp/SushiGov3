using System.Security.Cryptography;
using System.Text;

namespace SushiGo.Logic.Accounts
{
    public static class VerificationCodeGenerator
    {
        private const string AllowedDigits = "0123456789";
        private const int ByteValueCount = 256;

        private static readonly int unbiasedByteLimit = ByteValueCount - (ByteValueCount % AllowedDigits.Length);

        private static readonly RandomNumberGenerator generator = RandomNumberGenerator.Create();

        public static string GenerateCode()
        {
            StringBuilder code = new StringBuilder(VerificationRules.CodeLength);
            byte[] randomByte = new byte[1];

            while (code.Length < VerificationRules.CodeLength)
            {
                generator.GetBytes(randomByte);

                if (randomByte[0] < unbiasedByteLimit)
                {
                    code.Append(AllowedDigits[randomByte[0] % AllowedDigits.Length]);
                }
            }
            return code.ToString();
        }
    }
}
