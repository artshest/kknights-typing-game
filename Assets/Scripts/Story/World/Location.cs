using UnityEngine;

namespace KK.Story.World
{
    public sealed class Location : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private Collider2D _bounds;
        [SerializeField] private Transform[] _spawns;

        public string Id => _id;
        public Collider2D Bounds => _bounds;

        public Transform FindSpawn(string point)
        {
            foreach (var spawn in _spawns)
                if (spawn && spawn.name == point) return spawn;
            return null;
        }
    }
}
