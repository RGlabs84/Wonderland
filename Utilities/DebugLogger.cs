using System.Runtime.CompilerServices;
using UnityEngine;

namespace Wonderlan.Utilities
{
    public static class WL
    {
        /// <summary>
        /// Unified debug logger for Wonderlan.
        /// Automatically detects:
        /// - Calling file
        /// - Calling method
        /// - Line number
        /// </summary>
        public static void Log(
            string message,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            if (!Plugin.Debug_Enable.Value)
                return;

            if (ZNet.instance != null && !ZNet.instance.IsServer())
                return; // server-only logging

            string time = System.DateTime.Now.ToString("HH:mm:ss");

            // Extract filename only
            string fileName = System.IO.Path.GetFileNameWithoutExtension(file);

            Debug.Log($"[Wonderlan][{time}][{fileName}.{member}:{line}] {message}");
        }
    }
}
