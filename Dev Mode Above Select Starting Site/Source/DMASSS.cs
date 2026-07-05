using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace DMASSS
{
    [StaticConstructorOnStartup]
    public static class DMASSSMod
    {
        static DMASSSMod()
        {
            new Harmony("rimmies.dmasss").PatchAll();
        }
    }

    [HarmonyPatch(typeof(Page), "DrawPageTitle")]
    public static class Patch_Page_DrawPageTitle
    {
        private const int DevToolbarWindowId = 1593759361;
        private const float FallbackDevToolbarTop = 3f;
        private const float FallbackDevToolbarHeight = 25f;
        private const float GapBelowDevToolbar = 10f;
        private const float TitleHeight = 45f;

        public static bool Prefix(Page __instance, Rect rect)
        {
            if (!(__instance is Page_SelectStartingSite))
            {
                return true;
            }

            if (!Prefs.DevMode)
            {
                return true;
            }

            float titleTop = DevToolbarBottom() + GapBelowDevToolbar;
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0f, titleTop, rect.width, TitleHeight), __instance.PageTitle);
            Text.Font = GameFont.Small;
            return false;
        }

        private static float DevToolbarBottom()
        {
            var windows = Find.WindowStack.Windows;
            for (int i = 0; i < windows.Count; i++)
            {
                if (windows[i].ID == -DevToolbarWindowId)
                {
                    return windows[i].windowRect.yMax;
                }
            }
            return FallbackDevToolbarTop + FallbackDevToolbarHeight;
        }
    }
}
