using System.Globalization;
using System.Threading;

namespace SushiGo.Logic.Accounts
{
    public static class GuestFactory
    {
        private static int lastGuestId;

        public static Player CreateGuest()
        {
            int guestId;
            string username;

            do
            {
                guestId = Interlocked.Decrement(ref lastGuestId);
                username = ToGuestUsername(guestId);
            }
            while (SessionRegistry.IsUsernameInUse(username));

            return new Player(guestId, username, AccountRules.GuestFavoriteColor, AccountRules.GuestAvatarId);
        }

        public static string ToGuestUsername(int guestId)
        {
            int guestNumber = -guestId % AccountRules.GuestNumberCount;

            return AccountRules.GuestUsernamePrefix +
                guestNumber.ToString(AccountRules.GuestNumberFormat,
                CultureInfo.InvariantCulture);
        }
    }
}