using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.Spawns
{
    /// <summary>
    /// Placeholder for future raid blocking logic.
    /// Currently does nothing.
    /// </summary>
    [HarmonyPatch(typeof(RandEventSystem), "GetPossibleRandomEvents")]
    public static class RaidSafety
    {
        static void Postfix(ref List<KeyValuePair<RandomEvent, Vector3>> __result)
        {
            // Add raid filtering here if needed
        }
    }
}
