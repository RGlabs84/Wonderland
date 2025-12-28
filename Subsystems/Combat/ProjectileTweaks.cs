using HarmonyLib;

namespace Wonderlan.Subsystems.Combat
{
    /// <summary>
    /// Handles projectile velocity and spread multipliers.
    /// </summary>
    [HarmonyPatch]
    public static class ProjectileTweaks
    {
        // FireProjectileBurst is where projectile velocity/spread are applied
        [HarmonyPatch(typeof(Attack), "FireProjectileBurst")]
        [HarmonyPrefix]
        public static void FireProjectileBurstPrefix(Attack __instance)
        {
            // Velocity multiplier
            __instance.m_projectileVel *= Plugin.Combat_ProjectileVelocityMult.Value;

            // Spread multiplier (lower = tighter)
            __instance.m_projectileAccuracy *= Plugin.Combat_ProjectileSpreadMult.Value;
        }
    }
}
