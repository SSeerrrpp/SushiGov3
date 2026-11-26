using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class VerificationCodeGeneratorTests
    {
        [TestMethod]
        public void GenerateCode_NewCode_HasCodeLengthDigits()
        {
            string code = VerificationCodeGenerator.GenerateCode();

            Assert.AreEqual(VerificationRules.CodeLength, code.Length);
            Assert.IsTrue(code.All(character => character >= '0' && character <= '9'));
        }
    }
}
