using KK.Story.Dialogue;
using KK.Story.Interaction;
using UnityEngine;

namespace KK.Story.World
{
    public sealed class LocationExit : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _destination;
        [SerializeField] private string _spawn;
        [SerializeField, Tooltip("Вернуться в предыдущую локацию, если там есть одноимённая точка входа.")]
        private bool _returnToOrigin;
        public string Destination => _destination;
        public string Spawn => _spawn;
        public bool Available => isActiveAndEnabled;
        public Vector3 PromptPosition => transform.position + Vector3.up * 1.8f;

        public void Interact(DialogueView dialogue)
        {
            if (!Available) return;
            var loader = GetComponentInParent<LocationLoader>();
            if (!loader) return;
            var origin = _returnToOrigin && loader.PreviousId != null
                ? loader.FindLocation(loader.PreviousId) : null;
            loader.Travel(origin && origin.FindSpawn(_spawn) ? origin.Id : _destination, _spawn);
        }
    }
}
