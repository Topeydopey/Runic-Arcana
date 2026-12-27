using UnityEngine;
using UnityEngine.SceneManagement;

namespace RunicArcana
{
    /// <summary>
    /// Persistent root for fades, HUD, pause menu and codex. Spawned automatically from Resources before the
    /// first scene loads, so any scene can be played directly from the editor.
    /// </summary>
    public class GameSystems : MonoBehaviour
    {
        private const string PrefabName = "GameSystems";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var prefab = Resources.Load<GameObject>(PrefabName);
            var systems = Instantiate(prefab);
            systems.name = PrefabName;
            DontDestroyOnLoad(systems);
        }

        private void Awake()
        {
            GameSettings.Apply();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!GameScenes.IsGameplay(scene.name)) return;

            GameProgress.EnterScene(scene.name);
            RuneDatabase.Instance.GrantStoryRunes(scene.name);

            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && GameProgress.TryGetCheckpoint(scene.name, out var checkpoint))
                player.transform.position = new Vector3(checkpoint.x, checkpoint.y, player.transform.position.z);
        }
    }
}
