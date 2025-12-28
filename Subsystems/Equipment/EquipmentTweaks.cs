using System.Collections.Generic;
using HarmonyLib;

namespace Wonderlan.Subsystems.Equipment
{
    /// <summary>
    /// Only equipped items stay on the player after death.
    /// All unequipped items go into the tombstone.
    /// Controlled by Plugin.Equip_OnlyEquippedStaysOnDeath.
    /// </summary>
    [HarmonyPatch]
    public static class EquipmentTweaks
    {
        // Patch Player.CreateTombStone
        [HarmonyPatch(typeof(Player), "CreateTombStone")]
        [HarmonyPrefix]
        public static bool CreateTombstonePrefix(Player __instance, ref TombStone __result)
        {
            // If disabled, use vanilla behavior
            if (!Plugin.Equip_OnlyEquippedStaysOnDeath.Value)
                return true;

            // Only run on server
            if (ZNet.instance == null || !ZNet.instance.IsServer())
                return true;

            Inventory inv = __instance.GetInventory();
            List<ItemDrop.ItemData> allItems = inv.GetAllItems();

            List<ItemDrop.ItemData> equipped = new List<ItemDrop.ItemData>();
            List<ItemDrop.ItemData> unequipped = new List<ItemDrop.ItemData>();

            // Separate equipped vs unequipped
            foreach (var item in allItems)
            {
                if (item.m_equiped)
                    equipped.Add(item);
                else
                    unequipped.Add(item);
            }

            // Remove unequipped items from player inventory
            foreach (var item in unequipped)
            {
                inv.RemoveItem(item);
            }

            // Create tombstone containing ONLY unequipped items
            TombStone tomb = Player.CreateTombStone(__instance, unequipped);
            __result = tomb;

            // Skip original method
            return false;
        }
    }
}
