using KK.Story.Dialogue;
using KK.Story.Interaction;
using UnityEngine;

namespace KK.Story.World
{
    public sealed class LocationExit : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _destination;
        [SerializeField] private string _spawn;
        public string Destination => _destination;
        public string Spawn => _spawn;
        public bool Available => isActiveAndEnabled;
        public Vector3 PromptPosition => transform.position + Vector3.up * 1.8f;

        public void Interact(DialogueView dialogue)
        {
            var loader = GetComponentInParent<LocationLoader>();
            if (loader) loader.Travel(_destination, _spawn);
        }
    }
}
