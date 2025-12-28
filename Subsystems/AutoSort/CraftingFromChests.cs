using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.AutoSort
{
    public static class CraftingFromChests
    {
        public static bool TryPullItemFromNearbyChests(Player player, string itemName, int amount)
        {
            float radius = Plugin.Crafting_ChestScanRadius.Value;
            Vector3 center = player.transform.position;

            Collider[] hits = Physics.OverlapSphere(center, radius);
            long playerID = Game.instance.GetPlayerProfile().GetPlayerID();

            foreach (var hit in hits)
            {
                var container = hit.GetComponentInParent<Container>();
                if (container == null)
                    continue;

                // Access check (replaces old m_owner logic)
                if (!CheckAccess(container, playerID))
                    continue;

                var inv = container.GetInventory();
                var item = inv.GetItem(itemName);
                if (item == null)
                    continue;

                int take = Mathf.Min(amount, item.m_stack);
                inv.RemoveItem(item, take);
                amount -= take;

                if (amount <= 0)
                    return true;
            }

            return false;
        }

        private static bool CheckAccess(Container c, long playerID)
        {
            return (bool)AccessTools.Method(typeof(Container), "CheckAccess")
                .Invoke(c, new object[] { playerID });
        }
    }
}
