using HarmonyLib;
using UnityEngine;

namespace Wonderlan.Subsystems.UI
{
    /// <summary>
    /// Digital clock showing:
    /// - In-game time (HH:MM)
    /// - In-game day number
    /// - Real-world time (HH:MM)
    /// Positioned below the minimap.
    /// </summary>
    [HarmonyPatch(typeof(Hud), "OnGUI")]
    public static class ClockUI
    {
        static void Postfix(Hud __instance)
        {
            if (!Plugin.UI_ShowClock.Value)
                return;

            if (Hud.instance == null || Minimap.instance == null)
                return;

            // Minimap position
            var mmRect = Minimap.instance.m_smallRoot.rect;
            Vector2 mmCenter = mmRect.center;

            float x = mmCenter.x + Plugin.UI_ClockOffsetX.Value;
            float y = mmCenter.y + Plugin.UI_ClockOffsetY.Value;

            GUI.depth = 10;
            GUI.color = Color.white;

            string text = BuildClockString();
            Vector2 size = GUI.skin.label.CalcSize(new GUIContent(text));

            Rect rect = new Rect(
                x - size.x / 2f,
                y,
                size.x,
                size.y
            );

            GUI.Label(rect, text);
        }

        private static string BuildClockString()
        {
            // In-game time
            float dayFraction = EnvMan.instance != null ? EnvMan.instance.GetDayFraction() : 0f;
            int totalMinutes = Mathf.RoundToInt(dayFraction * 24f * 60f);
            int hours = (totalMinutes / 60) % 24;
            int minutes = totalMinutes % 60;

            // In-game day
            int day = EnvMan.instance != null ? EnvMan.instance.GetCurrentDay() : 0;

            // Real-world time
            string real = System.DateTime.Now.ToString("HH:mm");

            return $"Game: {hours:00}:{minutes:00}  Day {day}  Real: {real}";
        }
    }
}
