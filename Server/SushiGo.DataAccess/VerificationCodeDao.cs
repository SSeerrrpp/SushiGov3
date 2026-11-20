using SushiGo.DataAccess.Entities;
using System.Linq;

namespace SushiGo.DataAccess
{
    public class VerificationCodeDao
    {
        public VerificationCode FindCode(int accountId, VerificationPurpose purpose)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.VerificationCodes
                    .FirstOrDefault(code => code.AccountId == accountId && code.Purpose == purpose);
            }
        }

        public void SaveCode(VerificationCode newCode)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                VerificationCode storedCode = context.VerificationCodes
                    .FirstOrDefault(code => code.AccountId == newCode.AccountId && code.Purpose == newCode.Purpose);
                if (storedCode == null)
                {
                    context.VerificationCodes.Add(newCode);
                }
                else
                {
                    storedCode.Code = newCode.Code;
                    storedCode.ExpiresAt = newCode.ExpiresAt;
                    storedCode.FailedAttempts = 0;
                }
                context.SaveChanges();
            }
        }

        public void AddFailedAttempt(int verificationCodeId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                VerificationCode storedCode = context.VerificationCodes.Find(verificationCodeId);
                storedCode.FailedAttempts++;
                context.SaveChanges();

            }
        }

        public void MarkAccountAsVerified(int accountId, int verificationCodeId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Account account = context.Accounts.Find(accountId);
                VerificationCode usedCode = context.VerificationCodes.Find(verificationCodeId);

                account.IsVerified = true;
                context.VerificationCodes.Remove(usedCode);
                context.SaveChanges();
            }
        }
    }
}
