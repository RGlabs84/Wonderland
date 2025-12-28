using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.Environment
{
    /// <summary>
    /// Makes all dropped items float on water.
    /// Prevents sinking and stabilizes buoyancy.
    /// </summary>
    [HarmonyPatch]
    public static class FloatingItems
    {
        private const float FloatForce = 15f;
        private const float WaterOffset = 0.1f;

        // ------------------------------------------------------------
        // Patch ItemDrop.Update
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(ItemDrop), "Update")]
        [HarmonyPostfix]
        public static void FloatItems(ItemDrop __instance)
        {
            if (__instance == null || __instance.m_nview == null || !__instance.m_nview.IsValid())
                return;

            Rigidbody rb = __instance.m_body;
            if (rb == null)
                return;

            Vector3 pos = __instance.transform.position;

            // Check if item is in water
            if (Floating.IsInWater(pos, out float waterHeight))
            {
                // Lift item slightly above water surface
                float targetY = waterHeight + WaterOffset;

                if (pos.y < targetY)
                {
                    float force = FloatForce * Time.deltaTime;
                    rb.AddForce(Vector3.up * force, ForceMode.VelocityChange);
                }

                // Reduce downward velocity to prevent sinking
                if (rb.velocity.y < 0f)
                {
                    rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y * 0.25f, rb.velocity.z);
                }

                // Add slight drag for stability
                rb.drag = 2f;
                rb.angularDrag = 2f;
            }
            else
            {
                // Normal drag on land
                rb.drag = 0.05f;
                rb.angularDrag = 0.05f;
            }
        }
    }

    /// <summary>
    /// Helper for water detection.
    /// </summary>
    internal static class Floating
    {
        public static bool IsInWater(Vector3 pos, out float waterHeight)
        {
            waterHeight = WaterVolume.GetWaterLevel(pos, out bool isWater, out _);
            return isWater && pos.y < waterHeight + 1f;
        }
    }
}
