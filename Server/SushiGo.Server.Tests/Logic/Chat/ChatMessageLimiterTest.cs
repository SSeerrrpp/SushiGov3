
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Chat;

namespace SushiGo.Server.Tests.Logic.Chat
{
    [TestClass]
    public class ChatMessageLimiterTest
    {
        private static readonly DateTime StartTime = new DateTime(2026, 11, 29, 12, 0, 0, DateTimeKind.Utc);

        [TestMethod]
        public void AllowMessage_FirstMessage_ReturnsTrue()
        {
            ChatMessageLimiter limiter = new ChatMessageLimiter();

            Assert.IsTrue(limiter.AllowMessage(StartTime));
        }

        [TestMethod]
        public void AllowMessage_MessageTooSoon_ReturnsFalse()
        {
            ChatMessageLimiter limiter = new ChatMessageLimiter();
            limiter.AllowMessage(StartTime);

            Assert.IsFalse(limiter.AllowMessage(StartTime.AddMilliseconds(500)));
        }

        [TestMethod]
        public void AllowMessage_MessageAfterInterval_ReturnsTrue()
        {
            ChatMessageLimiter limiter = new ChatMessageLimiter();
            limiter.AllowMessage(StartTime);

            Assert.IsTrue(limiter.AllowMessage(StartTime.AddMilliseconds(ChatRules.MinMillisecondsBetweenMessages)));
        }

        [TestMethod]
        public void AllowMessage_RejectedMessage_KeepsLastAcceptedTime()
        {
            ChatMessageLimiter limiter = new ChatMessageLimiter();
            limiter.AllowMessage(StartTime);
            limiter.AllowMessage(StartTime.AddMilliseconds(500));

            Assert.IsTrue(limiter.AllowMessage(StartTime.AddMilliseconds(ChatRules.MinMillisecondsBetweenMessages)));
        }
    }
}
