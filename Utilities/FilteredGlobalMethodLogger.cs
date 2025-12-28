using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Utilities
{
    [HarmonyPatch]
    public static class FilteredGlobalMethodLogger
    {
        // Only log these subsystems
        private static readonly string[] AllowedClasses =
        {
            "AutoVacuum",
            "CraftingFromChests",
            "SmelterAutomation",
            "SanctuaryZones",
            "SpawnSafety"
        };

        // ------------------------------------------------------------
        // Target all Wonderlan methods, but filter later
        // ------------------------------------------------------------
        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var type in typeof(Plugin).Assembly.GetTypes())
            {
                if (!type.Namespace?.StartsWith("Wonderlan") ?? true)
                    continue;

                foreach (var method in type.GetMethods(
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                {
                    if (method.IsAbstract || method.IsGenericMethod)
                        continue;

                    yield return method;
                }
            }
        }

        // ------------------------------------------------------------
        // Prefix logger
        // ------------------------------------------------------------
        static void Prefix(MethodBase __originalMethod)
        {
            if (!Plugin.Debug_Enable.Value)
                return;

            if (ZNet.instance != null && !ZNet.instance.IsServer())
                return;

            string className = __originalMethod.DeclaringType.Name;

            if (!IsAllowed(className))
                return;

            string time = DateTime.Now.ToString("HH:mm:ss");
            string methodName = __originalMethod.Name;

            Debug.Log(
                $"<color=#4AA3FF>[Wonderlan][{time}][{className}.{methodName}]</color> ENTER"
            );
        }

        // ------------------------------------------------------------
        // Postfix logger
        // ------------------------------------------------------------
        static void Postfix(MethodBase __originalMethod)
        {
            if (!Plugin.Debug_Enable.Value)
                return;

            if (ZNet.instance != null && !ZNet.instance.IsServer())
                return;

            string className = __originalMethod.DeclaringType.Name;

            if (!IsAllowed(className))
                return;

            string time = DateTime.Now.ToString("HH:mm:ss");
            string methodName = __originalMethod.Name;

            Debug.Log(
                $"<color=#4AA3FF>[Wonderlan][{time}][{className}.{methodName}]</color> EXIT"
            );
        }

        // ------------------------------------------------------------
        // Helper: check if class is in allowed list
        // ------------------------------------------------------------
        private static bool IsAllowed(string className)
        {
            foreach (var allowed in AllowedClasses)
            {
                if (className.Equals(allowed, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
