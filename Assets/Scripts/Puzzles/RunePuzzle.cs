using System.Collections;
using System.Linq;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// A gate held shut by carved floor runes. Standing on a rune and activating it lights it; a wrong rune resets them all.
    /// Drawing one of the right runes nearby lights it too, so a player who reads the word can simply write it.
    /// </summary>
    public class RunePuzzle : MonoBehaviour
    {
        [SerializeField] private RunePuzzleTile[] tiles;
        [SerializeField] private GameObject gate;
        [SerializeField] private float drawRadius = 14f;
        [SerializeField] private AudioClip lightSound;
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip wrongSound;

        private Transform player;
        private bool isSolved;

        private void Start()
        {
            var playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
        }

        private void OnEnable() => RuneDrawingController.RuneDrawn += OnRuneDrawn;
        private void OnDisable() => RuneDrawingController.RuneDrawn -= OnRuneDrawn;

        private void Update()
        {
            if (isSolved) return;

            var tile = tiles.FirstOrDefault(t => t.PlayerIsOn && !t.IsLit);
            if (tile == null)
            {
                HudPrompt.Hide(this);
                return;
            }
            HudPrompt.Show(this, $"[{GameInput.ActivateRuneKey}]  Light this rune");
            if (!GameInput.ActivateRunePressed && !GameInput.InteractPressed) return;

            if (tile.IsPartOfSolution) Light(tile);
            else ResetTiles();
        }

        private void OnRuneDrawn(RuneDefinition rune)
        {
            if (isSolved || player == null || Vector2.Distance(player.position, transform.position) > drawRadius) return;

            // Wrong runes are ignored here: experimenting with the board shouldn't undo progress.
            var tile = tiles.FirstOrDefault(t => t.IsPartOfSolution && t.Rune == rune);
            if (tile != null) Light(tile);
        }

        private void Light(RunePuzzleTile tile)
        {
            if (!tile.IsLit) Sfx.Play(lightSound);
            tile.SetLit(true);
            if (tiles.All(t => t.IsLit || !t.IsPartOfSolution)) StartCoroutine(OpenGate());
        }

        private void ResetTiles()
        {
            foreach (var tile in tiles) tile.Reject();
            Sfx.Play(wrongSound);
        }

        private IEnumerator OpenGate()
        {
            isSolved = true;
            HudPrompt.Hide(this);
            yield return new WaitForSeconds(0.5f);
            Sfx.Play(openSound);
            Destroy(gate);
        }
    }
}
