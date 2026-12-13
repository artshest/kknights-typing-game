using KK.Story.Dialogue;
using UnityEngine;

namespace KK.Story.Interaction
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class InteractableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private DialogueData _dialogue;
        [SerializeField] private Sprite _afterInteraction;
        [SerializeField] private float _promptHeight = 1.3f;
        private System.Action _onRead;

        private System.Action _interaction;

        public void Configure(DialogueData data, System.Action onRead, System.Action interaction = null)
        {
            _dialogue = data;
            _afterInteraction = null;
            _onRead = onRead;
            _interaction = interaction;
        }

        public bool Available => isActiveAndEnabled && (_interaction != null || (_dialogue && _dialogue.Count > 0));
        public Vector3 PromptPosition => transform.position + Vector3.up * _promptHeight;

        public void Interact(DialogueView dialogue)
        {
            if (_afterInteraction) GetComponent<SpriteRenderer>().sprite = _afterInteraction;
            if (_interaction != null) _interaction();
            else dialogue.Open(_dialogue, _onRead);
        }
    }
}
