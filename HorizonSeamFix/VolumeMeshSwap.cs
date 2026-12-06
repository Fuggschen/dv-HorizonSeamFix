using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace HorizonSeamFix
{
    internal static class VolumeMeshSwap
    {
        private const int Subdivisions = 32;

        private static readonly Dictionary<CookeryLightVolumeRenderer, Mesh> originals = new Dictionary<CookeryLightVolumeRenderer, Mesh>();
        private static readonly Dictionary<Bounds, Mesh> replacements = new Dictionary<Bounds, Mesh>();

        public static void Apply(CookeryLightVolumeRenderer volume)
        {
            Mesh current = volume.boxMesh;
            if (current == null || originals.ContainsKey(volume))
            {
                return;
            }

            foreach (CookeryLightVolumeRenderer gone in originals.Keys.Where(v => v == null).ToList())
            {
                originals.Remove(gone);
            }

            if (!replacements.TryGetValue(current.bounds, out Mesh replacement))
            {
                replacement = SubdividedBox.Build(current.bounds, current.name, Subdivisions);
                replacements[current.bounds] = replacement;
            }

            originals[volume] = current;
            volume.boxMesh = replacement;
        }

        public static void RestoreAll()
        {
            foreach (KeyValuePair<CookeryLightVolumeRenderer, Mesh> pair in originals.Where(p => p.Key != null))
            {
                pair.Key.boxMesh = pair.Value;
            }
            originals.Clear();
        }
    }
}
