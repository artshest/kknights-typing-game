using KK.Story.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KK.Story.Tests
{
    public sealed class PlayerMovementTests : InputTestFixture
    {
        private PlayerMovement _player;
        private Rigidbody2D _body;
        private Keyboard _keyboard;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Story/Player/Player.prefab");
            _player = Object.Instantiate(prefab).GetComponent<PlayerMovement>();
            _body = _player.GetComponent<Rigidbody2D>();
            // В EditMode жизненный цикл MonoBehaviour запускаем вручную.
            InvokeLifecycle("Awake");
            _player.SetControlEnabled(true);
        }

        public override void TearDown()
        {
            if (_player)
            {
                _player.SetControlEnabled(false);
                Object.DestroyImmediate(_player.gameObject);
            }
            base.TearDown();
        }

        private void InvokeLifecycle(string name, params object[] args)
        {
            var method = typeof(PlayerMovement).GetMethod(name,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            method.Invoke(_player, args);
        }

        [Test]
        public void Colliders_AreAnchoredAtFeetAndTrunks()
        {
            Assert.That(_body.GetComponent<CapsuleCollider2D>().offset, Is.EqualTo(Vector2.zero));
            var room = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Story/Locations/TestRoom.prefab");
            var props = room.GetComponentsInChildren<CircleCollider2D>();
            Assert.That(props, Is.Not.Empty);
            foreach (var prop in props)
                Assert.That(prop.offset, Is.EqualTo(Vector2.zero), prop.name);
        }

        [TestCase(Key.W, "PlayerUp", false)]
        [TestCase(Key.S, "PlayerDown", false)]
        [TestCase(Key.A, "PlayerLeft", false)]
        [TestCase(Key.D, "PlayerLeft", true)]
        public void Facing_KeepsSpriteWhenStopped(Key key, string sprite, bool mirrored)
        {
            var visual = _player.GetComponent<SpriteRenderer>();
            Assert.That(visual.sprite.name, Is.EqualTo("PlayerDown"));
            Press(_keyboard[key]);
            InvokeLifecycle("FixedUpdate");
            Assert.That(visual.sprite.name, Is.EqualTo(sprite));
            Assert.That(visual.flipX, Is.EqualTo(mirrored));
            Release(_keyboard[key]);
            InvokeLifecycle("FixedUpdate");
            Assert.That(visual.sprite.name, Is.EqualTo(sprite));
            Assert.That(visual.flipX, Is.EqualTo(mirrored));
        }

        [Test]
        public void Diagonal_HasSameSpeedAsArrow()
        {
            Press(_keyboard.upArrowKey);
            InvokeLifecycle("FixedUpdate");
            Assert.That(_body.linearVelocity, Is.EqualTo(Vector2.up * 3.5f));
            Release(_keyboard.upArrowKey);
            Press(_keyboard.wKey);
            Press(_keyboard.dKey);
            InvokeLifecycle("FixedUpdate");
            Assert.That(_body.linearVelocity.magnitude, Is.EqualTo(3.5f).Within(.001f));
            Assert.That(_body.linearVelocity.x, Is.EqualTo(_body.linearVelocity.y));
        }

        [Test]
        public void FocusAndControl_MustBothBeRestored()
        {
            Press(_keyboard.aKey);
            InvokeLifecycle("FixedUpdate");
            Assert.That(_body.linearVelocity.x, Is.LessThan(0));
            InvokeLifecycle("OnApplicationFocus", false);
            Assert.That(_body.linearVelocity, Is.EqualTo(Vector2.zero));
            _player.SetControlEnabled(false);
            InvokeLifecycle("OnApplicationFocus", true);
            InvokeLifecycle("FixedUpdate");
            Assert.That(_body.linearVelocity, Is.EqualTo(Vector2.zero));
            _player.SetControlEnabled(true);
            InputSystem.Update();
            InvokeLifecycle("FixedUpdate");
            Assert.That(_body.linearVelocity.x, Is.LessThan(0));
        }
    }
}
