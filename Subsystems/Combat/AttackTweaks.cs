using HarmonyLib;

namespace Wonderlan.Subsystems.Combat
{
    /// <summary>
    /// Handles all attack-related multipliers:
    /// - Attack stamina cost
    /// - Attack movement slowdown
    /// - Attack rotation slowdown
    /// - Bow draw speed
    /// - Bow draw stamina drain
    /// </summary>
    [HarmonyPatch]
    public static class AttackTweaks
    {
        // ------------------------------------------------------------
        // Attack stamina cost
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Attack), "GetAttackStamina")]
        [HarmonyPostfix]
        public static void AttackStaminaPostfix(ref float __result)
        {
            __result *= Plugin.Combat_AttackStaminaMult.Value;
        }

        // ------------------------------------------------------------
        // Attack movement slowdown
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Humanoid), "GetAttackSpeedFactorMovement")]
        [HarmonyPostfix]
        public static void AttackMoveSlowPostfix(ref float __result)
        {
            __result *= Plugin.Combat_AttackMoveSlowMult.Value;
        }

        // ------------------------------------------------------------
        // Attack rotation slowdown
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Humanoid), "GetAttackSpeedFactorRotation")]
        [HarmonyPostfix]
        public static void AttackTurnSlowPostfix(ref float __result)
        {
            __result *= Plugin.Combat_AttackTurnSlowMult.Value;
        }

        // ------------------------------------------------------------
        // Bow draw speed
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Humanoid), "GetAttackDrawPercentage")]
        [HarmonyPostfix]
        public static void BowDrawSpeedPostfix(ref float __result)
        {
            __result *= Plugin.Combat_BowDrawSpeedMult.Value;
        }

        // ------------------------------------------------------------
        // Bow draw stamina drain
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Attack), "Update")]
        [HarmonyPostfix]
        public static void BowDrawStaminaPostfix(Attack __instance)
        {
            if (__instance == null)
                return;

            if (__instance.m_bowDraw && __instance.m_drawStaminaDrain > 0f)
            {
                __instance.m_drawStaminaDrain *= Plugin.Combat_BowDrawStaminaMult.Value;
            }
        }
    }
}
