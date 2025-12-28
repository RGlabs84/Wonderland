using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.AutoSort
{
    public static class AutoVacuum
    {
        public static void VacuumItems(Container container, float radius)
        {
            var nview = GetNView(container);
            if (nview == null || !nview.IsOwner())
                return;

            Vector3 center = container.transform.position;
            Collider[] hits = Physics.OverlapSphere(center, radius);

            var inv = container.GetInventory();

            foreach (var hit in hits)
            {
                var drop = hit.GetComponentInParent<ItemDrop>();
                if (drop == null)
                    continue;

                // Skip if item is being held or not ready
                var dropNView = drop.GetComponent<ZNetView>();
                if (dropNView == null || !dropNView.IsValid())
                    continue;

                // Move item into container
                var item = drop.m_itemData;
                if (item == null)
                    continue;

                if (inv.AddItem(item))
                {
                    ZNetScene.instance.Destroy(drop.gameObject);
                }
            }
        }

        private static ZNetView GetNView(Container c)
        {
            return (ZNetView)AccessTools.Field(typeof(Container), "m_nview").GetValue(c);
        }
    }
}
