using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace RunicArcana
{
    /// <summary>Plays footsteps that match the ground under the player.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class PlayerFootsteps : MonoBehaviour
    {
        [SerializeField] private FootstepSurfaces surfaces;
        [Tooltip("Used on dirt, and on any tile the surfaces don't list.")]
        [SerializeField] private AudioClip[] defaultSounds;
        [SerializeField] private float stepInterval = 0.3f;
        [SerializeField] private Vector2 feetOffset = new(0f, -0.5f);

        private List<Tilemap> ground;
        private AudioSource audioSource;
        private AudioClip lastClip;
        private float nextStepTime;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.loop = false;
            // Solid tilemaps are walls and water. Of the rest, whatever is drawn on top is what the player walks on.
            ground = FindObjectsByType<Tilemap>(FindObjectsSortMode.None)
                .Where(map => map.GetComponent<TilemapCollider2D>() == null)
                .OrderByDescending(map => map.GetComponent<TilemapRenderer>().sortingOrder)
                .ToList();
        }

        /// <summary>Call every frame while walking.</summary>
        public void Walk()
        {
            if (Time.time < nextStepTime) return;
            nextStepTime = Time.time + stepInterval;

            var sounds = surfaces.SoundsFor(TileUnderfoot()) ?? defaultSounds;
            if (sounds.Length == 0) return;

            // The same step twice in a row sounds mechanical.
            var clip = sounds[Random.Range(0, sounds.Length)];
            if (clip == lastClip) clip = sounds[(System.Array.IndexOf(sounds, clip) + 1) % sounds.Length];
            lastClip = clip;
            audioSource.PlayOneShot(clip);
        }

        private TileBase TileUnderfoot()
        {
            var feet = transform.position + (Vector3)feetOffset;
            foreach (var map in ground)
            {
                var tile = map.GetTile(map.WorldToCell(feet));
                if (tile != null) return tile;
            }
            return null;
        }
    }
}
