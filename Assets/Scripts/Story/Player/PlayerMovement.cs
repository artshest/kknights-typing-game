using UnityEngine;
using UnityEngine.InputSystem;

namespace KK.Story.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputAction _move;
        [SerializeField, Min(0)] private float _speed = 3.5f;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Sprite _down;
        [SerializeField] private Sprite _up;
        [SerializeField] private Sprite _left;

        private Rigidbody2D _body;
        private bool _allowed = true;
        private bool _focused = true;
        public Vector2 Facing { get; private set; } = Vector2.down;
        public bool CanMove => _move.enabled;

        private void Awake() => _body = GetComponent<Rigidbody2D>();
        private void OnEnable() => RefreshInput();
        private void OnDisable() => Stop();
        private void OnDestroy() => _move.Dispose();

        public void SetControlEnabled(bool allowed)
        {
            _allowed = allowed;
            RefreshInput();
        }

        private void OnApplicationFocus(bool focused)
        {
            _focused = focused;
            RefreshInput();
        }

        private void RefreshInput()
        {
            if (_allowed && _focused && isActiveAndEnabled)
                _move.Enable();
            else
                Stop();
        }

        private void Stop()
        {
            _move.Disable();
            if (_body) _body.linearVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            if (!_move.enabled) return;
            Vector2 direction = _move.ReadValue<Vector2>().normalized;
            _body.linearVelocity = direction * _speed;
            if (direction == Vector2.zero || direction == Facing) return;

            Facing = direction;
            _visual.flipX = direction.x > 0;
            _visual.sprite = direction.x != 0 ? _left : direction.y > 0 ? _up : _down;
        }
    }
}
