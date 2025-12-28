using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace Wonderlan
{

    [BepInPlugin(ModGuid, ModName, ModVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "your.mod.guid";
        public const string ModGuid = "wonderlan.core";
        public const string ModName = "Wonderlan";
        public const string ModVersion = "2.6.9";

        private Harmony _harmony;

        // Sailing
        public static ConfigEntry<float> BoatSpeedMultiplier;

        // Food
        public static ConfigEntry<bool> Food_FullBuffUntilExpire;

        // Spawn safety
        public static ConfigEntry<bool> SafeMeadows;
        public static ConfigEntry<bool> SafeBlackForest;
        public static ConfigEntry<bool> NoNightSpawnsAnywhere;
        public static ConfigEntry<bool> BlockAshlandsOutside;
        public static ConfigEntry<bool> BlockMistlandsOutside;
        public static ConfigEntry<bool> BlockPlainsOutside;
        public static ConfigEntry<bool> LogBlockedSpawns;

        // Server config refresh
        public static ConfigEntry<bool> Server_AutoReloadConfig;
        public static ConfigEntry<float> Server_ConfigReloadIntervalSeconds;

        // Combat
        public static ConfigEntry<float> Combat_AttackStaminaMult;
        public static ConfigEntry<float> Combat_AttackMoveSlowMult;
        public static ConfigEntry<float> Combat_AttackTurnSlowMult;
        public static ConfigEntry<float> Combat_BowDrawSpeedMult;
        public static ConfigEntry<float> Combat_BowDrawStaminaMult;
        public static ConfigEntry<float> Combat_ProjectileVelocityMult;
        public static ConfigEntry<float> Combat_ProjectileSpreadMult;
        public static ConfigEntry<float> Combat_DamageMult;
        public static ConfigEntry<float> Combat_StaggerMult;
        public static ConfigEntry<float> Combat_BackstabMult;

        // Movement & stamina
        public static ConfigEntry<float> Move_RunStaminaMult;
        public static ConfigEntry<float> Move_JumpStaminaMult;
        public static ConfigEntry<float> Move_DodgeStaminaMult;
        public static ConfigEntry<float> Move_SwimStaminaMult;
        public static ConfigEntry<float> Move_SneakStaminaMult;
        public static ConfigEntry<float> Move_StaminaRegenMult;
        public static ConfigEntry<float> Move_RunSpeedMult;
        public static ConfigEntry<float> Move_WalkSpeedMult;
        public static ConfigEntry<float> Move_MinStaminaFloor;

        // UI – clock/compass
        public static ConfigEntry<bool> UI_ShowClock;
        public static ConfigEntry<bool> UI_ShowCompass;
        public static ConfigEntry<float> UI_ClockOffsetX;
        public static ConfigEntry<float> UI_ClockOffsetY;
        public static ConfigEntry<float> UI_CompassOffsetX;
        public static ConfigEntry<float> UI_CompassOffsetY;

        // Equipment death behavior
        public static ConfigEntry<bool> Equip_OnlyEquippedStaysOnDeath;

        // Smelter / Furnace
        public static ConfigEntry<bool> Smelter_InfiniteFuel;
        public static ConfigEntry<bool> Furnace_InfiniteFuel;
        public static ConfigEntry<float> Smelter_SmeltTimeMult;
        public static ConfigEntry<int> Smelter_MaxOre;
        public static ConfigEntry<int> Smelter_MaxFuel;
        public static ConfigEntry<int> Furnace_MaxOre;
        public static ConfigEntry<int> Furnace_MaxFuel;
        public static ConfigEntry<float> Smelter_ChestScanRadius;
        public static ConfigEntry<bool> Smelter_LeaveOneOreInChest;

        // Auto-vacuum / crafting from chests
        public static ConfigEntry<float> Vacuum_ScanRadius;
        public static ConfigEntry<float> Vacuum_ChestSearchRadius;
        public static ConfigEntry<float> Vacuum_Interval;
        public static ConfigEntry<float> Crafting_ChestRadius;

        //Debug
        public static ConfigEntry<bool> Debug_Enable;

        private float _configReloadTimer;

        private void Awake()
        {
         Harmony harmony = new Harmony(GUID); harmony.PatchAll();

            //Debug
            Debug_Enable = Config.Bind("Debug", "EnableDebugLogging", true,
                "If true, Wonderlan will print detailed debug logs to the console.");

            // Sailing
            BoatSpeedMultiplier = Config.Bind("Sailing", "BoatSpeedMultiplier", 1.25f,
                "Multiplies the effective sail force of all ships.");

            // Food
            Food_FullBuffUntilExpire = Config.Bind("Food", "FullFoodBuffUntilExpire", true,
                "Food buffs stay at full strength until the timer expires.");

            // Spawns – starter biomes
            SafeMeadows = Config.Bind("Spawns – Starter Biomes", "SafeMeadowsMode", true,
                "Blocks dangerous mobs in Meadows at night.");
            SafeBlackForest = Config.Bind("Spawns – Starter Biomes", "SafeBlackForestMode", true,
                "Blocks dangerous mobs in Black Forest at night.");

            // Spawns – global
            NoNightSpawnsAnywhere = Config.Bind("Spawns – Global", "NoNightSpawnsAnywhere", false,
                "Disables natural creature spawns at night in all biomes.");

            // Spawns – cross-biome
            BlockAshlandsOutside = Config.Bind("Spawns – Cross‑Biome", "BlockAshlandsMobsOutsideAshlands", true,
                "Blocks Ashlands mobs outside Ashlands.");
            BlockMistlandsOutside = Config.Bind("Spawns – Cross‑Biome", "BlockMistlandsMobsOutsideMistlands", true,
                "Blocks Mistlands mobs outside Mistlands.");
            BlockPlainsOutside = Config.Bind("Spawns – Cross‑Biome", "BlockPlainsMobsOutsidePlains", true,
                "Blocks Plains mobs outside Plains.");
            LogBlockedSpawns = Config.Bind("Spawns – Debug", "LogBlockedSpawns", true,
                "Logs every blocked spawn.");

            // Server config reload
            Server_AutoReloadConfig = Config.Bind("Server", "AutoReloadConfig", true,
                "Automatically reload config on server.");
            Server_ConfigReloadIntervalSeconds = Config.Bind("Server", "ConfigReloadIntervalSeconds", 300f,
                "Config reload interval in seconds.");

            // Combat
            Combat_AttackStaminaMult = Config.Bind("Combat", "AttackStaminaMult", 1f, "");
            Combat_AttackMoveSlowMult = Config.Bind("Combat", "AttackMoveSlowMult", 1f, "");
            Combat_AttackTurnSlowMult = Config.Bind("Combat", "AttackTurnSlowMult", 1f, "");
            Combat_BowDrawSpeedMult = Config.Bind("Combat", "BowDrawSpeedMult", 1f, "");
            Combat_BowDrawStaminaMult = Config.Bind("Combat", "BowDrawStaminaMult", 1f, "");
            Combat_ProjectileVelocityMult = Config.Bind("Combat", "ProjectileVelocityMult", 1f, "");
            Combat_ProjectileSpreadMult = Config.Bind("Combat", "ProjectileSpreadMult", 1f, "");
            Combat_DamageMult = Config.Bind("Combat", "DamageMult", 1f, "");
            Combat_StaggerMult = Config.Bind("Combat", "StaggerMult", 1f, "");
            Combat_BackstabMult = Config.Bind("Combat", "BackstabMult", 1f, "");

            // Movement
            Move_RunStaminaMult = Config.Bind("Movement", "RunStaminaMult", 1f, "");
            Move_JumpStaminaMult = Config.Bind("Movement", "JumpStaminaMult", 1f, "");
            Move_DodgeStaminaMult = Config.Bind("Movement", "DodgeStaminaMult", 1f, "");
            Move_SwimStaminaMult = Config.Bind("Movement", "SwimStaminaMult", 1f, "");
            Move_SneakStaminaMult = Config.Bind("Movement", "SneakStaminaMult", 1f, "");
            Move_StaminaRegenMult = Config.Bind("Movement", "StaminaRegenMult", 1f, "");
            Move_RunSpeedMult = Config.Bind("Movement", "RunSpeedMult", 1f, "");
            Move_WalkSpeedMult = Config.Bind("Movement", "WalkSpeedMult", 1f, "");
            Move_MinStaminaFloor = Config.Bind("Movement", "MinStaminaFloor", 0f, "");

            // UI
            UI_ShowClock = Config.Bind("UI – Clock/Compass", "ShowClock", true, "");
            UI_ShowCompass = Config.Bind("UI – Clock/Compass", "ShowCompass", true, "");
            UI_ClockOffsetX = Config.Bind("UI – Clock/Compass", "ClockOffsetX", 0f, "");
            UI_ClockOffsetY = Config.Bind("UI – Clock/Compass", "ClockOffsetY", -20f, "");
            UI_CompassOffsetX = Config.Bind("UI – Clock/Compass", "CompassOffsetX", 0f, "");
            UI_CompassOffsetY = Config.Bind("UI – Clock/Compass", "CompassOffsetY", 20f, "");

            // Equipment
            Equip_OnlyEquippedStaysOnDeath = Config.Bind("Equipment", "OnlyEquippedStaysOnDeath", true, "");

            // Smelter / Furnace
            Smelter_InfiniteFuel = Config.Bind("Smelter", "SmelterInfiniteFuel", true, "");
            Furnace_InfiniteFuel = Config.Bind("Smelter", "FurnaceInfiniteFuel", true, "");
            Smelter_SmeltTimeMult = Config.Bind("Smelter", "SmeltTimeMult", 1f, "");
            Smelter_MaxOre = Config.Bind("Smelter", "SmelterMaxOre", 10, "");
            Smelter_MaxFuel = Config.Bind("Smelter", "SmelterMaxFuel", 10, "");
            Furnace_MaxOre = Config.Bind("Smelter", "FurnaceMaxOre", 20, "");
            Furnace_MaxFuel = Config.Bind("Smelter", "FurnaceMaxFuel", 20, "");
            Smelter_ChestScanRadius = Config.Bind("Smelter", "ChestScanRadius", 20f, "");
            Smelter_LeaveOneOreInChest = Config.Bind("Smelter", "LeaveOneOreInChest", true, "");

            // Vacuum / crafting
            Vacuum_ScanRadius = Config.Bind("Vacuum", "ScanRadiusAroundPlayer", 25f, "");
            Vacuum_ChestSearchRadius = Config.Bind("Vacuum", "ChestSearchRadius", 20f, "");
            Vacuum_Interval = Config.Bind("Vacuum", "VacuumIntervalSeconds", 1f, "");
            Crafting_ChestRadius = Config.Bind("Crafting", "ChestCraftRadius", 20f, "");

            _harmony = new Harmony(ModGuid);
            _harmony.PatchAll();

            Logger.LogInfo($"{ModName} {ModVersion} loaded");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }

        private void Update()
        {
            if (!Server_AutoReloadConfig.Value)
                return;

            if (ZNet.instance == null || !ZNet.instance.IsServer())
                return;

            _configReloadTimer += Time.deltaTime;
            if (_configReloadTimer >= Server_ConfigReloadIntervalSeconds.Value)
            {
                _configReloadTimer = 0f;
                try
                {
                    Config.Reload();
                    Logger.LogInfo("[ServerConfig] Reloaded configuration from disk.");
                }
                catch (Exception e)
                {
                    Logger.LogError($"[ServerConfig] Failed to reload config: {e}");
                }
            }
        }
    }
}
