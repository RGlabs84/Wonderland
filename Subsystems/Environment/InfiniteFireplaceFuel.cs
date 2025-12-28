using HarmonyLib;

namespace Wonderlan.Subsystems.Environment
{
    [HarmonyPatch(typeof(Fireplace), "UpdateFireplace")]
    public static class InfiniteFireplaceFuel
    {
        [HarmonyPrefix]
        public static void Prefix(Fireplace __instance)
        {
            // Only run on server
            if (ZNet.instance == null || !ZNet.instance.IsServer())
                return;

            // If the user disabled infinite fuel, do nothing
            if (!Plugin.Fireplace_InfiniteFuel.Value)
                return;

            // If fireplace already has infinite fuel enabled, do nothing
            if (__instance.m_infiniteFuel)
                return;

            // Force fuel to max
            __instance.SetFuel(__instance.m_maxFuel);
        }
    }
}
