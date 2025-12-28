using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.Environment
{
    /// <summary>
    /// Sanctuary Zones:
    /// - Ward-based safe areas
    /// - 30m radius
    /// - No damage
    /// - No aggro
    /// - No stamina drain
    /// - No skill loss
    /// - Deletes projectiles
    /// </summary>
    [HarmonyPatch]
    public static class SanctuaryZones
    {
        private const float SanctuaryRadius = 30f;

        // ------------------------------------------------------------
        // 1. Check if a position is inside any ward sanctuary
        // ------------------------------------------------------------
        public static bool IsInSanctuary(Vector3 pos)
        {
            foreach (var ward in PrivateArea.m_allAreas)
            {
                if (ward == null || !ward.m_nview.IsValid())
                    continue;

                if (!ward.m_enabled)
                    continue;

                float dist = Vector3.Distance(pos, ward.transform.position);
                if (dist <= SanctuaryRadius)
                    return true;
            }

            return false;
        }

        // ------------------------------------------------------------
        // 2. Block incoming damage
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Character), "Damage")]
        [HarmonyPrefix]
        public static bool BlockDamage(Character __instance, HitData hit)
        {
            if (__instance == null)
                return true;

            if (IsInSanctuary(__instance.transform.position))
            {
                // No damage inside sanctuary
                return false;
            }

            return true;
        }

        // ------------------------------------------------------------
        // 3. Block stamina drain
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Player), "UseStamina")]
        [HarmonyPrefix]
        public static bool BlockStamina(Player __instance, float v)
        {
            if (__instance == null)
                return true;

            if (IsInSanctuary(__instance.transform.position))
            {
                // No stamina drain
                return false;
            }

            return true;
        }

        // ------------------------------------------------------------
        // 4. Block skill loss on death
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Skills), "OnDeath")]
        [HarmonyPrefix]
        public static bool BlockSkillLoss(Skills __instance)
        {
            Player p = __instance.m_player;
            if (p != null && IsInSanctuary(p.transform.position))
            {
                // No skill loss
                return false;
            }

            return true;
        }

        // ------------------------------------------------------------
        // 5. Block aggro (mobs cannot target players)
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(BaseAI), "CanSeeTarget")]
        [HarmonyPostfix]
        public static void BlockAggro(BaseAI __instance, Character target, ref bool __result)
        {
            if (target == null)
                return;

            if (IsInSanctuary(target.transform.position))
            {
                __result = false;
            }
        }

        // ------------------------------------------------------------
        // 6. Delete projectiles entering sanctuary
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Projectile), "Update")]
        [HarmonyPrefix]
        public static bool BlockProjectiles(Projectile __instance)
        {
            if (__instance == null)
                return true;

            if (IsInSanctuary(__instance.transform.position))
            {
                // Delete projectile
                if (__instance.m_nview != null && __instance.m_nview.IsValid())
                    ZNetScene.instance.Destroy(__instance.gameObject);
                else
                    Object.Destroy(__instance.gameObject);

                return false;
            }

            return true;
        }
    }
}
