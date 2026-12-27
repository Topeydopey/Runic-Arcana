using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace RunicArcana
{
    /// <summary>Which footsteps go with which ground tiles.</summary>
    [CreateAssetMenu(menuName = "Runic Arcana/Footstep Surfaces")]
    public class FootstepSurfaces : ScriptableObject
    {
        [Serializable]
        private class Surface
        {
            public string name;
            public TileBase[] tiles;
            public AudioClip[] sounds;
        }

        [SerializeField] private Surface[] surfaces;

        /// <returns>The tile's footsteps, or null if it isn't listed.</returns>
        public AudioClip[] SoundsFor(TileBase tile)
        {
            foreach (var surface in surfaces)
                if (Array.IndexOf(surface.tiles, tile) >= 0) return surface.sounds;
            return null;
        }
    }
}
