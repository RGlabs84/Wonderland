using HarmonyLib;

namespace Wonderlan.Subsystems.Movement
{
    [HarmonyPatch]
    public static class StaminaAndMovementTweaks
    {
        // ------------------------------------------------------------
        // 1. Modify stamina regen
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Player), "AddStamina")]
        [HarmonyPrefix]
        public static void AddStaminaPrefix(Player __instance, ref float v)
        {
            if (!Plugin.Stamina_RegenMult.Enabled)
                return;

            v *= Plugin.Stamina_RegenMult.Value;
        }

        // ------------------------------------------------------------
        // 2. Modify stamina usage
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Player), "UseStamina")]
        [HarmonyPrefix]
        public static void UseStaminaPrefix(Player __instance, ref float v)
        {
            if (!Plugin.Stamina_UsageMult.Enabled)
                return;

            v *= Plugin.Stamina_UsageMult.Value;
        }

        // ------------------------------------------------------------
        // 3. Modify run/sneak/swim/dodge drains
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Player), "UpdateStats")]
        [HarmonyPostfix]
        public static void UpdateStatsPostfix(Player __instance)
        {
            if (Plugin.Stamina_RunDrainMult.Enabled)
                __instance.m_runStaminaDrain *= Plugin.Stamina_RunDrainMult.Value;

            if (Plugin.Stamina_SneakDrainMult.Enabled)
                __instance.m_sneakStaminaDrain *= Plugin.Stamina_SneakDrainMult.Value;

            if (Plugin.Stamina_SwimDrainMult.Enabled)
            {
                __instance.m_swimStaminaDrainMinSkill *= Plugin.Stamina_SwimDrainMult.Value;
                __instance.m_swimStaminaDrainMaxSkill *= Plugin.Stamina_SwimDrainMult.Value;
            }

            if (Plugin.Stamina_DodgeCostMult.Enabled)
                __instance.m_dodgeStaminaUsage *= Plugin.Stamina_DodgeCostMult.Value;
        }
    }
}
