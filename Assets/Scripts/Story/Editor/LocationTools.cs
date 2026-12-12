using System;
using System.Collections.Generic;
using System.IO;
using KK.Story.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace KK.Story.Editor
{
    public static class LocationTools
    {
        internal const string Folder = "Assets/Prefabs/Story/Locations";
        internal const string Story = "Assets/Prefabs/Story/StoryMode.prefab";
        private const string Template = Folder + "/LocationTemplate.prefab";
        private const string CreateMenu = "KK/Story/Create Location";

        [MenuItem(CreateMenu, true)]
        private static bool CanCreate() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(CreateMenu)]
        private static void Create()
        {
            var path = EditorUtility.SaveFilePanelInProject("Создать локацию", "NewLocation",
                "prefab", "Имя файла станет идентификатором локации.", Folder);
            if (string.IsNullOrEmpty(path)) return;
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null && stage.scene.isDirty)
            {
                Debug.LogWarning("Сохраните открытый префаб перед созданием локации.");
                return;
            }
            var created = CreateLocation(path);
            Selection.activeObject = created;
            EditorGUIUtility.PingObject(created);
        }

        public static GameObject CreateLocation(string path)
        {
            var id = Path.GetFileNameWithoutExtension(path);
            if (!path.StartsWith(Folder + "/", StringComparison.Ordinal) || path.Contains("..") ||
                !path.EndsWith(".prefab", StringComparison.Ordinal) || string.IsNullOrWhiteSpace(id) ||
                File.Exists(path) || LoadStory().FindLocation(id))
                throw new ArgumentException($"Нужно уникальное имя префаба внутри {Folder}.");

            // Сохраняем самостоятельный префаб, чтобы правки шаблона не меняли готовые карты.
            var source = PrefabUtility.LoadPrefabContents(Template);
            try
            {
                source.name = id;
                var data = new SerializedObject(source.GetComponent<Location>());
                data.FindProperty("_id").stringValue = id;
                data.ApplyModifiedPropertiesWithoutUndo();
                if (!PrefabUtility.SaveAsPrefabAsset(source, path))
                    throw new IOException($"Не удалось сохранить {path}");
            }
            finally { PrefabUtility.UnloadPrefabContents(source); }

            var created = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            using (var scope = new PrefabUtility.EditPrefabContentsScope(Story))
            {
                var loader = new SerializedObject(scope.prefabContentsRoot.GetComponent<LocationLoader>());
                var locations = loader.FindProperty("_locations");
                int index = locations.arraySize;
                locations.arraySize++;
                locations.GetArrayElementAtIndex(index).objectReferenceValue = created.GetComponent<Location>();
                loader.ApplyModifiedPropertiesWithoutUndo();
            }
            return created;
        }

        private static LocationLoader LoadStory() =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Story).GetComponent<LocationLoader>();

        [MenuItem("KK/Story/Validate Locations")]
        private static void ValidateMenu()
        {
            var issues = ValidateLocations();
            if (issues.Count == 0) Debug.Log("Проверка локаций пройдена.");
            else foreach (var issue in issues) Debug.LogError(issue);
        }

        public static List<string> ValidateLocations()
        {
            var errors = new List<string>();
            var loader = LoadStory();
            var registry = new SerializedObject(loader).FindProperty("_locations");
            var ids = new HashSet<string>();
            for (int i = 0; i < registry.arraySize; i++)
            {
                var map = registry.GetArrayElementAtIndex(i).objectReferenceValue as Location;
                if (!map) errors.Add($"StoryMode — пустая ссылка на локацию [{i}]");
                else if (string.IsNullOrWhiteSpace(map.Id) || !ids.Add(map.Id))
                    errors.Add($"StoryMode — пустой или повторный ID у {map.name}");
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { Folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var map = root.GetComponent<Location>();
                if (!map) { errors.Add($"{path} — нет Location"); continue; }
                if (path != Template && loader.FindLocation(map.Id) != map)
                    errors.Add($"{path} — проверьте регистрацию в StoryMode");
                if (!map.Bounds || !map.Bounds.transform.IsChildOf(root.transform))
                    errors.Add($"{path} — нет локальных границ камеры");
                if (!map.FindSpawn("InitialSpawn")) errors.Add($"{path} — нет InitialSpawn");
                var names = new HashSet<string>();
                var points = new SerializedObject(map).FindProperty("_spawns");
                for (int i = 0; i < points.arraySize; i++)
                {
                    var point = points.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                    if (!point || !point.IsChildOf(root.transform) || !names.Add(point.name))
                        errors.Add($"{path} — неверная или повторная точка [{i}]");
                    else if (map.Bounds is BoxCollider2D box)
                    {
                        Vector2 pos = box.transform.InverseTransformPoint(point.position);
                        if (!new Rect(box.offset - box.size / 2, box.size).Contains(pos))
                            errors.Add($"{path} — {point.name} за границей карты");
                    }
                }
                foreach (var exit in root.GetComponentsInChildren<LocationExit>(true))
                {
                    var target = loader.FindLocation(exit.Destination);
                    if (!target || !target.FindSpawn(exit.Spawn))
                        errors.Add($"{path} — {exit.name} ведёт в неизвестную точку {exit.Destination}/{exit.Spawn}");
                }
            }
            return errors;
        }
    }
}
