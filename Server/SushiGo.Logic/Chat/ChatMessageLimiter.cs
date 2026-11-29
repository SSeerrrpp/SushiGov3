using System;
using System.Runtime.CompilerServices;

namespace SushiGo.Logic.Chat
{
    public class ChatMessageLimiter
    {
        private DateTime lastMessageSentAt = DateTime.MinValue;

        public bool AllowMessage(DateTime now)
        {
            bool isAllowed = (now - lastMessageSentAt).TotalMilliseconds >= ChatRules.MinMillisecondsBetweenMessages;

            if(isAllowed)
            {
                lastMessageSentAt = now;
            }

            return isAllowed;
        }
    }
}
