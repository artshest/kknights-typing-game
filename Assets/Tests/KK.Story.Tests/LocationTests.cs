using System.Collections.Generic;
using KK.Story.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace KK.Story.Tests
{
    public sealed class LocationTests
    {
        [Test]
        public void LocationAssets_PassEditorValidation()
        {
            Assert.That(KK.Story.Editor.LocationTools.ValidateLocations(), Is.Empty);
        }

        [Test]
        public void Template_HasEmptyGroupsAndPaintableLayers()
        {
            var template = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/Story/Locations/LocationTemplate.prefab");
            foreach (var group in new[] { "Environment", "Interactables", "NPC", "Transitions" })
                Assert.That(template.transform.Find(group).childCount, Is.Zero, group);
            Assert.That(template.transform.Find("SpawnPoints/InitialSpawn"), Is.Not.Null);
            foreach (var layer in new[] { "Ground", "GroundDetails", "Obstacles", "Collision", "Foreground" })
                Assert.That(template.transform.Find("Grid/" + layer).GetComponent<UnityEngine.Tilemaps.Tilemap>(),
                    Is.Not.Null, layer);
            var palette = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Story/Palettes/Prototype.prefab");
            Assert.That(palette.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>().GetUsedTilesCount(),
                Is.GreaterThanOrEqualTo(3));
        }

        [Test]
        public void TownSquare_HasStoryLandmarksAndShelterRoute()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Story/StoryMode.prefab");
            var loader = root.GetComponent<LocationLoader>();
            var town = loader.FindLocation("TownSquare");
            Assert.That(town, Is.Not.Null);
            Assert.That(((BoxCollider2D)town.Bounds).size, Is.EqualTo(new Vector2(40, 32)));
            Assert.That(town.FindSpawn("FromDungeon"), Is.Not.Null);
            // Доступность взаимодействия зависит от активности экземпляра в сцене.
            var instance = Object.Instantiate(town);
            try
            {
                foreach (var path in new[] { "Interactables/Sign", "Interactables/Embers", "NPC/Scout" })
                    Assert.That(instance.transform.Find(path).GetComponent<Interaction.InteractableObject>().Available,
                        Is.True, path);
            }
            finally { Object.DestroyImmediate(instance.gameObject); }

            var entrance = town.transform.Find("Transitions/ToShelter").GetComponent<LocationExit>();
            Assert.That(entrance.Destination, Is.EqualTo("Shelter"));
            var shelter = loader.FindLocation(entrance.Destination);
            Assert.That(shelter.FindSpawn(entrance.Spawn), Is.Not.Null);
            var exit = shelter.transform.Find("Transitions/ReturnOutside").GetComponent<LocationExit>();
            Assert.That(exit.Destination, Is.EqualTo(town.Id));
            Assert.That(town.FindSpawn(exit.Spawn), Is.Not.Null);
            Assert.That(loader.FindLocation("TestRoom").FindSpawn(exit.Spawn), Is.Not.Null);
        }

        [Test]
        public void AllReachableExits_ResolveToSpawnInsideDestination()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Story/StoryMode.prefab");
            var loader = root.GetComponent<LocationLoader>();
            Assert.That(loader.Current.FindSpawn("InitialSpawn"), Is.Not.Null);
            var pending = new Queue<Location>();
            var visited = new HashSet<string>();
            pending.Enqueue(loader.Current);
            while (pending.Count > 0)
            {
                var location = pending.Dequeue();
                if (!visited.Add(location.Id)) continue;
                foreach (var exit in location.GetComponentsInChildren<LocationExit>())
                {
                    var next = loader.FindLocation(exit.Destination);
                    Assert.That(next, Is.Not.Null, exit.name);
                    var spawn = next.FindSpawn(exit.Spawn);
                    Assert.That(spawn, Is.Not.Null, exit.name);
                    var bounds = next.Bounds as BoxCollider2D;
                    Assert.That(bounds, Is.Not.Null, next.Id);
                    Vector2 point = bounds.transform.InverseTransformPoint(spawn.position);
                    Assert.That(new Rect(bounds.offset - bounds.size / 2, bounds.size).Contains(point),
                        Is.True, spawn.name);
                    pending.Enqueue(next);
                }
            }
            Assert.That(visited, Does.Contain("Shelter"));
        }
    }
}
