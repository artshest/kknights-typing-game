using KK.Story.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KK.Story.Editor
{
    [InitializeOnLoad]
    public static class TestRoomLauncher
    {
        private const string Menu = "KK/Story/Play Test Room";
        private const string Selected = "KK/Story/Play Selected Location";

        static TestRoomLauncher()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode)
                    SessionState.EraseString(Menu);
            };
        }

        [MenuItem(Menu, true)]
        private static bool CanLaunch() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(Menu)]
        private static void Launch() => LaunchPath(LocationTools.Folder + "/TestRoom.prefab");

        private static string SelectedPath()
        {
            if (Selection.activeObject is GameObject selected && EditorUtility.IsPersistent(selected) &&
                selected.GetComponent<Location>())
                return AssetDatabase.GetAssetPath(selected);
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            return stage != null && stage.prefabContentsRoot && stage.prefabContentsRoot.GetComponent<Location>()
                ? stage.assetPath : null;
        }

        [MenuItem(Selected, true)]
        private static bool CanPlaySelected() => CanLaunch() && !string.IsNullOrEmpty(SelectedPath());

        [MenuItem(Selected)]
        private static void PlaySelected() => LaunchPath(SelectedPath());

        private static void LaunchPath(string path)
        {
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null && stage.scene.isDirty)
            {
                Debug.LogWarning("Сохраните изменения префаба перед запуском.");
                return;
            }
            var location = AssetDatabase.LoadAssetAtPath<GameObject>(path)?.GetComponent<Location>();
            if (!location || !location.Bounds || !location.FindSpawn("InitialSpawn"))
            {
                Debug.LogError("Выберите префаб локации с границами камеры и точкой InitialSpawn.");
                return;
            }
            if (EditorSettings.enterPlayModeOptionsEnabled &&
                EditorSettings.enterPlayModeOptions.HasFlag(EnterPlayModeOptions.DisableSceneReload))
            {
                Debug.LogError("Для тестовой комнаты включите перезагрузку сцены при входе в Play Mode.");
                return;
            }
            SessionState.SetString(Menu, path);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            var path = SessionState.GetString(Menu, "");
            if (path.Length == 0) return;
            SessionState.EraseString(Menu);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LocationTools.Story);
            var location = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab || !location)
            {
                Debug.LogError($"Не удалось загрузить StoryMode или {path}");
                EditorApplication.ExitPlaymode();
                return;
            }
            // До Awake сцена может ещё не входить в список загруженных сцен.
            foreach (var root in Resources.FindObjectsOfTypeAll<GameObject>())
                if (root.scene.IsValid() && !root.transform.parent &&
                    !UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(root.scene) && root.scene == SceneManager.GetActiveScene())
                    root.SetActive(false);

            var room = Object.Instantiate(prefab);
            var loader = room.GetComponent<LocationLoader>();
            var previous = loader.Current;
            if (PrefabUtility.GetCorrespondingObjectFromSource(previous.gameObject) != location)
            {
                previous.gameObject.SetActive(false);
                var instance = Object.Instantiate(location, previous.transform.parent, false);
                var settings = new SerializedObject(loader);
                settings.FindProperty("_current").objectReferenceValue = instance.GetComponent<Location>();
                settings.ApplyModifiedPropertiesWithoutUndo();
                Object.Destroy(previous.gameObject);
            }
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
