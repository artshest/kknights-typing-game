using System.Reflection;
using KK.Story.Dialogue;
using KK.Story.Interaction;
using KK.Story.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KK.Story.Tests
{
    public sealed class InteractionTests : InputTestFixture
    {
        private GameObject _root;
        private PlayerMovement _player;
        private DialogueView _dialogue;
        private PlayerInteractor _input;

        public override void Setup()
        {
            base.Setup();
            InputSystem.AddDevice<Keyboard>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Story/StoryMode.prefab");
            _root = Object.Instantiate(prefab);
            _root.transform.position = new Vector3(200, 200);
            _player = _root.GetComponentInChildren<PlayerMovement>();
            _dialogue = _root.GetComponentInChildren<DialogueView>();
            _input = _root.GetComponent<PlayerInteractor>();
            _player.SetControlEnabled(true);
        }

        public override void TearDown()
        {
            if (_player) _player.SetControlEnabled(false);
            if (_root) Object.DestroyImmediate(_root);
            base.TearDown();
        }

        private IInteractable FindTarget()
        {
            Physics2D.SyncTransforms();
            var method = typeof(PlayerInteractor).GetMethod("FindTarget",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return (IInteractable)method.Invoke(_input, null);
        }

        [Test]
        public void Target_RespectsRadiusAndFacing()
        {
            Assert.That(FindTarget(), Is.Null);
            var targets = _root.GetComponentsInChildren<InteractableObject>();
            Assert.That(targets.Length, Is.GreaterThanOrEqualTo(2));
            targets[0].transform.position = _player.transform.position + Vector3.up;
            targets[1].transform.position = _player.transform.position + Vector3.down;
            Assert.That(FindTarget(), Is.SameAs(targets[1]));
            targets[1].enabled = false;
            Assert.That(FindTarget(), Is.SameAs(targets[0]));
            targets[0].transform.position += Vector3.up * .3f;
            Assert.That(FindTarget(), Is.Null);
        }

        [Test]
        public void Scout_BlocksMovementUntilLastLineAndCanRepeat()
        {
            _player.transform.localPosition = new Vector3(3, -3);
            var target = FindTarget();
            Assert.That(target, Is.Not.Null);
            var data = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Data/Story/Dialogue/Scout.asset");
            target.Interact(_dialogue);
            for (int i = 0; i < data.Count; i++)
            {
                Assert.That(_dialogue.IsOpen, Is.True);
                Assert.That(_player.CanMove, Is.False);
                _dialogue.Advance();
            }
            Assert.That(_dialogue.IsOpen, Is.False);
            Assert.That(_player.CanMove, Is.True);
            target.Interact(_dialogue);
            Assert.That(_dialogue.IsOpen, Is.True);
            _dialogue.Close();
            Assert.That(_player.CanMove, Is.True);
        }
    }
}
