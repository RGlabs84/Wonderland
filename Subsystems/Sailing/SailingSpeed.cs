using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.Sailing
{
    /// <summary>
    /// Multiplies the sail force factor for all ships.
    /// Controlled by Plugin.BoatSpeedMultiplier.
    /// </summary>
    [HarmonyPatch(typeof(Ship), "UpdateSail")]
    public static class SailingSpeed
    {
        static void Prefix(Ship __instance)
        {
            float mult = Plugin.BoatSpeedMultiplier.Value;

            // No change needed
            if (Mathf.Approximately(mult, 1f))
                return;

            // Multiply sail force
            __instance.m_sailForceFactor *= mult;
        }
    }
}
