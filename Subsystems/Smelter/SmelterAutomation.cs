using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.Smelter
{
    [HarmonyPatch]
    public static class SmelterAutomation
    {
        // ------------------------------------------------------------
        // 1. Apply configurable storage + smelt time on Awake
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Smelter), "Awake")]
        [HarmonyPostfix]
        public static void SmelterAwakePostfix(Smelter __instance)
        {
            bool isFurnace = __instance.name.ToLower().Contains("blast");

            if (isFurnace)
            {
                __instance.m_maxOre = Plugin.Furnace_MaxOre.Value;
                __instance.m_maxFuel = Plugin.Furnace_MaxFuel.Value;
            }
            else
            {
                __instance.m_maxOre = Plugin.Smelter_MaxOre.Value;
                __instance.m_maxFuel = Plugin.Smelter_MaxFuel.Value;
            }

            // Smelt time multiplier
            __instance.m_secPerProduct *= Plugin.Smelter_SmeltTimeMult.Value;
        }

        // ------------------------------------------------------------
        // 2. Unlimited fuel + ore pulling
        // ------------------------------------------------------------
        [HarmonyPatch(typeof(Smelter), "UpdateSmelter")]
        [HarmonyPrefix]
        public static void UpdateSmelterPrefix(Smelter __instance)
        {
            if (ZNet.instance == null || !ZNet.instance.IsServer())
                return;

            bool isFurnace = __instance.name.ToLower().Contains("blast");

            // Unlimited fuel
            if (isFurnace)
            {
                if (Plugin.Furnace_InfiniteFuel.Value)
                    __instance.SetFuel(__instance.m_maxFuel);
            }
            else
            {
                if (Plugin.Smelter_InfiniteFuel.Value)
                    __instance.SetFuel(__instance.m_maxFuel);
            }

            // Pull ore if there's space
            if (__instance.GetQueueSize() < __instance.m_maxOre)
            {
                PullOreFromNearbyChests(__instance, isFurnace);
            }
        }

        // ------------------------------------------------------------
        // 3. Pull ore from nearby chests
        // ------------------------------------------------------------
        private static void PullOreFromNearbyChests(Smelter smelter, bool isFurnace)
        {
            float radius = Plugin.Smelter_ChestScanRadius.Value;
            Vector3 center = smelter.transform.position;

            Collider[] hits = Physics.OverlapSphere(center, radius);
            foreach (var hit in hits)
            {
                var container = hit.GetComponentInParent<Container>();
                if (container == null)
                    continue;

                var inv = container.GetInventory();
                var items = inv.GetAllItems();

                foreach (var item in items)
                {
                    if (!IsOreForThisSmelter(item, isFurnace))
                        continue;

                    // Leave one ore behind if configured
                    if (Plugin.Smelter_LeaveOneOreInChest.Value && item.m_stack <= 1)
                        continue;

                    // Add one ore to smelter
                    if (QueueOre(smelter, item))
                    {
                        inv.RemoveItem(item, 1);
                        return; // Only pull one ore per tick
                    }
                }
            }
        }

        // ------------------------------------------------------------
        // 4. Determine if an item is valid ore for this smelter
        // ------------------------------------------------------------
        private static bool IsOreForThisSmelter(ItemDrop.ItemData item, bool isFurnace)
        {
            string name = item.m_shared.m_name.ToLower();

            if (isFurnace)
                return name.Contains("ore") || name.Contains("scrap") || name.Contains("metal");

            return name.Contains("ore") || name.Contains("scrap");
        }

        // ------------------------------------------------------------
        // 5. Queue ore into smelter safely
        // ------------------------------------------------------------
        private static bool QueueOre(Smelter smelter, ItemDrop.ItemData item)
        {
            string prefabName = item.m_dropPrefab.name;

            // Validate prefab exists
            GameObject prefab = ZNetScene.instance.GetPrefab(prefabName);
            if (prefab == null)
                return false;

            smelter.QueueOre(prefabName);
            return true;
        }
    }
}
