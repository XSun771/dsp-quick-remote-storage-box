using UnityEngine;

namespace QuickRemoteStorageBox
{
    /// <summary>
    /// Prevents the Escape key that closed a mod UI element from also
    /// reaching GameMain.PausingInputLogic on the following update.
    /// </summary>
    internal static class EscapeGuard
    {
        private static int _suppressUntilFrame = -1;

        public static bool IsActive
        {
            get { return Time.frameCount <= _suppressUntilFrame; }
        }

        public static void Suppress(int frames = 2)
        {
            _suppressUntilFrame = Time.frameCount + frames;
            VFInput.escape = false;
            VFInput.delayedEscape = false;
        }
    }
}
