using HarmonyLib;

namespace HorizonSeamFix
{
    [HarmonyPatch(typeof(CookeryLightVolumeRenderer), "LateUpdate")]
    internal static class CookeryLateUpdatePatch
    {
        private static void Prefix(CookeryLightVolumeRenderer __instance)
        {
            if (Main.Enabled)
            {
                VolumeMeshSwap.Apply(__instance);
            }
        }
    }
}
