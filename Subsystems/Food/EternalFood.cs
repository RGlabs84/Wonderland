using HarmonyLib;

namespace Wonderlan.Subsystems.Food
{
    /// <summary>
    /// Keeps food buffs at full strength until the timer expires.
    /// Controlled by Plugin.Food_FullBuffUntilExpire.
    /// </summary>
    [HarmonyPatch]
    public static class EternalFood
    {
        // Max Health stays at full food value
        [HarmonyPatch(typeof(SE_Stats), "GetMaxHealthModifier")]
        [HarmonyPostfix]
        public static void FullHealth(SE_Stats __instance, ref float __result)
        {
            if (!Plugin.Food_FullBuffUntilExpire.Value)
                return;

            __result = __instance.m_foodHealth;
        }

        // Max Stamina stays at full food value
        [HarmonyPatch(typeof(SE_Stats), "GetMaxStaminaModifier")]
        [HarmonyPostfix]
        public static void FullStamina(SE_Stats __instance, ref float __result)
        {
            if (!Plugin.Food_FullBuffUntilExpire.Value)
                return;

            __result = __instance.m_foodStamina;
        }

        // Max Eitr stays at full food value
        [HarmonyPatch(typeof(SE_Stats), "GetMaxEitrModifier")]
        [HarmonyPostfix]
        public static void FullEitr(SE_Stats __instance, ref float __result)
        {
            if (!Plugin.Food_FullBuffUntilExpire.Value)
                return;

            __result = __instance.m_foodEitr;
        }
    }
}
