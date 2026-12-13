using System.Collections.Generic;
using KK.Story.Dialogue;
using KK.Story.Player;
using KK.Story.Flow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KK.Story.Interaction
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DialogueView _dialogue;
        [SerializeField] private Camera _camera;
        [SerializeField] private RectTransform _prompt;
        [SerializeField, Min(0)] private float _radius = 1.25f;
        [SerializeField] private LayerMask _targets;
        private readonly List<Collider2D> _hits = new();
        private IInteractable _target;
        private StoryStateMachine _flow;

        private void Awake() => _flow = GetComponent<StoryStateMachine>();

        private void Update()
        {
            _target = null;
            var keyboard = Keyboard.current;
            if (keyboard == null || !Application.isFocused) return;
            if (_flow && _flow.HandleOverlay(keyboard.escapeKey.wasPressedThisFrame, keyboard.enterKey.wasPressedThisFrame)) return;
            bool interact = keyboard.eKey.wasPressedThisFrame;
            if (_dialogue.IsOpen)
            {
                if (keyboard.escapeKey.wasPressedThisFrame) _dialogue.Close();
                else if (interact || keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)
                    _dialogue.Advance();
                return;
            }

            if (!_player.CanMove) return;
            _target = FindTarget();
            if (interact && _target != null)
            {
                _target.Interact(_dialogue);
                _target = null;
            }
        }

        private IInteractable FindTarget()
        {
            Vector2 origin = _player.transform.position;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(_targets);
            Physics2D.OverlapCircle(origin, _radius, filter, _hits);
            float best = float.PositiveInfinity;
            IInteractable selected = null;
            foreach (var hit in _hits)
            {
                if (!hit.TryGetComponent<IInteractable>(out var candidate) || !candidate.Available) continue;
                Vector2 delta = (Vector2)hit.transform.position - origin;
                float distance = delta.magnitude;
                if (distance > _radius) continue;
                // При близких расстояниях приоритет у цели перед героем.
                float score = distance - .25f * Vector2.Dot(_player.Facing, delta.normalized);
                if (score >= best) continue;
                best = score;
                selected = candidate;
            }
            return selected;
        }

        private void LateUpdate()
        {
            bool visible = _target is Object obj && obj && _target.Available;
            _prompt.gameObject.SetActive(visible);
            if (visible) _prompt.position = _camera.WorldToScreenPoint(_target.PromptPosition);
        }

        private void OnDisable()
        {
            _target = null;
            if (_prompt) _prompt.gameObject.SetActive(false);
            if (_dialogue) _dialogue.Close();
        }
    }
}
