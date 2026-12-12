using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KK.Story.Editor
{
    [InitializeOnLoad]
    public static class TestRoomLauncher
    {
        private const string Menu = "KK/Story/Play Test Room";
        private const string Path = "Assets/Prefabs/Story/StoryMode.prefab";

        static TestRoomLauncher()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode)
                    SessionState.EraseBool(Menu);
            };
        }

        [MenuItem(Menu, true)]
        private static bool CanLaunch() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(Menu)]
        private static void Launch()
        {
            if (EditorSettings.enterPlayModeOptionsEnabled &&
                EditorSettings.enterPlayModeOptions.HasFlag(EnterPlayModeOptions.DisableSceneReload))
            {
                Debug.LogError("Для тестовой комнаты включите перезагрузку сцены при входе в Play Mode.");
                return;
            }
            SessionState.SetBool(Menu, true);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            if (!SessionState.GetBool(Menu, false)) return;
            SessionState.EraseBool(Menu);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Path);
            if (!prefab)
            {
                Debug.LogError($"Не найден префаб {Path}");
                EditorApplication.ExitPlaymode();
                return;
            }
            // До Awake сцена может ещё не входить в список загруженных сцен.
            foreach (var root in Resources.FindObjectsOfTypeAll<GameObject>())
                if (root.scene.IsValid() && !root.transform.parent &&
                    !UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(root.scene) && root.scene == SceneManager.GetActiveScene())
                    root.SetActive(false);

            var room = Object.Instantiate(prefab);
            SceneManager.sceneLoaded += OnLoaded;

            void OnLoaded(Scene scene, LoadSceneMode mode)
            {
                SceneManager.sceneLoaded -= OnLoaded;
                foreach (var root in scene.GetRootGameObjects())
                    if (root != room) root.SetActive(false);
            }
        }
    }
}
