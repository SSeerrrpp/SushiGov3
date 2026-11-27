using System.Runtime.InteropServices;
using System.Windows;
using log4net;

namespace SushiGo.Client.Views.Shared
{
    public static class ClipboardCopier
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(ClipboardCopier));

        public static bool TryCopy(string text)
        {
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (COMException ex)
            {
                logger.Warn("Could not copy a room code to the clipboard", ex);
                return false;
            }
        }
    }
}
