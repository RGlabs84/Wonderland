using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.Spawns
{
    /// <summary>
    /// Controls all spawn filtering:
    /// - Night spawn blocking
    /// - Safe Meadows / Safe Black Forest
    /// - Cross-biome spawn restrictions
    /// - Logging
    /// </summary>
    [HarmonyPatch(typeof(SpawnSystem), "UpdateSpawnList")]
    public static class SpawnSafety
    {
        static void Prefix(List<SpawnSystem.SpawnData> spawners)
        {
            if (spawners == null || spawners.Count == 0)
                return;

            foreach (var spawner in spawners)
            {
                if (spawner == null || spawner.m_prefab == null)
                    continue;

                string name = spawner.m_prefab.name.ToLower();
                Heightmap.Biome biome = spawner.m_biome;

                // ------------------------------------------------------------
                // 1. GLOBAL NIGHT SPAWN BLOCKER
                // ------------------------------------------------------------
                if (Plugin.NoNightSpawnsAnywhere.Value && EnvMan.IsNight())
                {
                    spawner.m_enabled = false;
                    LogBlocked($"Blocked (global night): {name} in {biome}");
                    continue;
                }

                // ------------------------------------------------------------
                // 2. SAFE STARTER BIOMES (Meadows / Black Forest)
                // ------------------------------------------------------------
                bool isDangerous =
                    name.Contains("fuling") ||
                    name.Contains("seeker") ||
                    name.Contains("charred");

                if (isDangerous && EnvMan.IsNight())
                {
                    bool isMeadows = biome.HasFlag(Heightmap.Biome.Meadows);
                    bool isBlackForest = biome.HasFlag(Heightmap.Biome.BlackForest);

                    if (Plugin.SafeMeadows.Value && isMeadows)
                    {
                        spawner.m_enabled = false;
                        LogBlocked($"Blocked (safe meadows): {name}");
                        continue;
                    }

                    if (Plugin.SafeBlackForest.Value && isBlackForest)
                    {
                        spawner.m_enabled = false;
                        LogBlocked($"Blocked (safe black forest): {name}");
                        continue;
                    }
                }

                // ------------------------------------------------------------
                // 3. BLOCK ASHLANDS MOBS OUTSIDE ASHLANDS
                // ------------------------------------------------------------
                if (Plugin.BlockAshlandsOutside.Value)
                {
                    bool isAshlandsMob =
                        name.Contains("charred") ||
                        name.Contains("ash") ||
                        name.Contains("magma") ||
                        name.Contains("surtling");

                    if (isAshlandsMob && !biome.HasFlag(Heightmap.Biome.AshLands))
                    {
                        spawner.m_enabled = false;
                        LogBlocked($"Blocked (ashlands outside): {name} in {biome}");
                        continue;
                    }
                }

                // ------------------------------------------------------------
                // 4. BLOCK MISTLANDS MOBS OUTSIDE MISTLANDS
                // ------------------------------------------------------------
                if (Plugin.BlockMistlandsOutside.Value)
                {
                    bool isMistlandsMob =
                        name.Contains("seeker") ||
                        name.Contains("gjall") ||
                        name.Contains("tick") ||
                        name.Contains("dvergr");

                    if (isMistlandsMob && !biome.HasFlag(Heightmap.Biome.Mistlands))
                    {
                        spawner.m_enabled = false;
                        LogBlocked($"Blocked (mistlands outside): {name} in {biome}");
                        continue;
                    }
                }

                // ------------------------------------------------------------
                // 5. BLOCK PLAINS MOBS OUTSIDE PLAINS
                // ------------------------------------------------------------
                if (Plugin.BlockPlainsOutside.Value)
                {
                    bool isPlainsMob =
                        name.Contains("fuling") ||
                        name.Contains("lox") ||
                        name.Contains("growth") ||
                        name.Contains("deathskito");

                    if (isPlainsMob && !biome.HasFlag(Heightmap.Biome.Plains))
                    {
                        spawner.m_enabled = false;
                        LogBlocked($"Blocked (plains outside): {name} in {biome}");
                        continue;
                    }
                }
            }
        }

        private static void LogBlocked(string msg)
        {
            if (Plugin.LogBlockedSpawns.Value)
            {
                ZLog.Log("[SpawnSafety] " + msg);
            }
        }
    }
}
