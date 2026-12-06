using System.Reflection;

using HarmonyLib;

using UnityModManagerNet;

namespace HorizonSeamFix
{
    public static class Main
    {
        public static bool Enabled { get; private set; }

        private static bool Load(UnityModManager.ModEntry modEntry)
        {
            Enabled = true;
            modEntry.OnToggle = OnToggle;
            new Harmony(modEntry.Info.Id).PatchAll(Assembly.GetExecutingAssembly());
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Enabled = value;
            if (!value)
            {
                VolumeMeshSwap.RestoreAll();
            }
            return true;
        }
    }
}
