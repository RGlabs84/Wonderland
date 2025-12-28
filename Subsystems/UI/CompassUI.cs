using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.UI
{
    /// <summary>
    /// Digital compass showing cardinal directions.
    /// Positioned above the minimap.
    /// </summary>
    [HarmonyPatch(typeof(Hud), "OnGUI")]
    public static class CompassUI
    {
        static void Postfix(Hud __instance)
        {
            if (!Plugin.UI_ShowCompass.Value)
                return;

            if (Hud.instance == null || Minimap.instance == null || Player.m_localPlayer == null)
                return;

            // Minimap position
            var mmRect = Minimap.instance.m_smallRoot.rect;
            Vector2 mmCenter = mmRect.center;

            float x = mmCenter.x + Plugin.UI_CompassOffsetX.Value;
            float y = mmCenter.y - Plugin.UI_CompassOffsetY.Value;

            GUI.depth = 10;
            GUI.color = Color.white;

            string text = BuildCompassString();
            Vector2 size = GUI.skin.label.CalcSize(new GUIContent(text));

            Rect rect = new Rect(
                x - size.x / 2f,
                y - size.y,
                size.x,
                size.y
            );

            GUI.Label(rect, text);
        }

        private static string BuildCompassString()
        {
            Player p = Player.m_localPlayer;
            if (p == null)
                return "";

            float yaw = p.transform.eulerAngles.y;
            return YawToCardinal(yaw);
        }

        private static string YawToCardinal(float yaw)
        {
            yaw = (yaw + 360f) % 360f;

            string[] dirs = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            int index = Mathf.RoundToInt(yaw / 45f) % 8;

            return dirs[index];
        }
    }
}
