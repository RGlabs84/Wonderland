using HarmonyLib;

namespace Wonderlan.Subsystems.Combat
{
    /// <summary>
    /// Handles outgoing damage, stagger, and backstab multipliers.
    /// </summary>
    [HarmonyPatch]
    public static class DamageTweaks
    {
        // ------------------------------------------------------------
        // Global outgoing damage multiplier
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(HitData), "GetTotalDamage")]
        [HarmonyPostfix]
        public static void DamageMultPostfix(ref float __result)
        {
            __result *= Plugin.Combat_DamageMult.Value;
        }

        // ------------------------------------------------------------
        // Stagger + Backstab multipliers
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(HitData), "ApplyResistance")]
        [HarmonyPostfix]
        public static void StaggerBackstabPostfix(HitData __instance)
        {
            __instance.m_staggerMultiplier *= Plugin.Combat_StaggerMult.Value;
            __instance.m_backstabBonus *= Plugin.Combat_BackstabMult.Value;
        }
    }
}
