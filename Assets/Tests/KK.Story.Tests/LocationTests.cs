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
