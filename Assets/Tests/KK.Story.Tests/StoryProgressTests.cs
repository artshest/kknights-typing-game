using KK.Story.Dialogue;
using KK.Story.Interaction;
using KK.Story.Player;
using KK.Story.Progress;
using KK.Story.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KK.Story.Tests
{
    public sealed class StoryProgressTests : InputTestFixture
    {
        private GameObject _root;
        private DialogueView _dialogue;
        private NoteView Note => _root.GetComponentInChildren<NoteView>();
        private StoryLocation _map;
        private StoryProgress _progress;

        public override void Setup()
        {
            base.Setup();
            InputSystem.AddDevice<Keyboard>();
            _root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/Story/StoryMode.prefab"));
            _dialogue = _root.GetComponentInChildren<DialogueView>();
            _progress = new StoryProgress();
        }

        public override void TearDown()
        {
            if (_map) Object.DestroyImmediate(_map.gameObject);
            _root.GetComponentInChildren<PlayerMovement>().SetControlEnabled(false);
            Object.DestroyImmediate(_root);
            base.TearDown();
        }

        private void Visit(string id)
        {
            if (_map) Object.DestroyImmediate(_map.gameObject);
            var prefab = _root.GetComponent<LocationLoader>().FindLocation(id);
            _map = Object.Instantiate(prefab).GetComponent<StoryLocation>();
            Refresh();
        }

        private void Refresh() => _map.Apply(_progress, Refresh, Note);

        private void Read(string path, bool cancel = false)
        {
            var actor = _map.transform.Find(path).GetComponent<InteractableObject>();
            Assert.That(actor.Available, Is.True, path);
            actor.Interact(_dialogue);
            Assert.That(_dialogue.IsOpen, Is.True);
            if (cancel) _dialogue.Close();
            for (int i = 0; i < 20 && _dialogue.IsOpen; i++) _dialogue.Advance();
            Assert.That(_dialogue.IsOpen, Is.False);
        }

        private bool ExitOpen(string name) =>
            _map.transform.Find("Transitions/" + name).GetComponent<LocationExit>().Available;

        [Test]
        public void Note_RejectsEmptyTextAndCannotBeOverwritten()
        {
            Assert.That(_progress.WriteNote("Рано"), Is.False);
            _progress.Complete(StoryStep.ReadSign);
            Assert.That(_progress.Complete(StoryStep.WriteNote), Is.False);
            Assert.That(_progress.WriteNote("   "), Is.False);
            Assert.That(_progress.WriteNote("Снег"), Is.True);
            Assert.That(_progress.WriteNote("Замена"), Is.False);
            Assert.That(_progress.HeroNote, Is.EqualTo("Снег"));
            Assert.That(new StoryProgress().HeroNote, Is.Null);
        }

        [Test]
        public void CancelAndEarlyInteractions_DoNotAdvance()
        {
            Visit("TownSquare");
            Read("Interactables/Embers");
            Read("Interactables/Sign", true);
            Assert.That(_progress.Step, Is.EqualTo(StoryStep.ReadSign));
            Assert.That(ExitOpen("ToShelter"), Is.False);
            Assert.That(_map.transform.Find("NPC/Scout").gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Episode_CompletesWithoutOptionalDialogues_AndRestoresWorld()
        {
            Visit("TownSquare");
            Read("Interactables/Sign");
            Assert.That(_progress.Step, Is.EqualTo(StoryStep.WriteNote));
            var sign = _map.transform.Find("Interactables/Sign").GetComponent<InteractableObject>();
            sign.Interact(_dialogue);
            Assert.That(Note.IsOpen, Is.True);
            Note.Confirm();
            Assert.That(Note.IsOpen, Is.True);
            Note.Cancel();
            Assert.That(_progress.Step, Is.EqualTo(StoryStep.WriteNote));
            sign.Interact(_dialogue);
            const string text = "  Ёж <b> & снег! ";
            Note.GetComponentInChildren<TMPro.TMP_InputField>().text = text;
            Note.Confirm();
            Assert.That(_progress.HeroNote, Is.EqualTo(text));
            Read("Interactables/Embers");
            Assert.That(ExitOpen("ToShelter"), Is.False);
            Read("NPC/Scout");
            Assert.That(ExitOpen("ToShelter"), Is.True);

            Visit("Shelter");
            Assert.That(ExitOpen("ToDungeon"), Is.False);
            Read("NPC/Baker");
            Visit("TownSquare");
            Assert.That(_map.transform.Find("Interactables/Sign").GetComponent<SpriteRenderer>().sprite.name,
                Is.EqualTo("ClearSign"));
            Visit("Shelter");
            Assert.That(ExitOpen("ToDungeon"), Is.True);

            Visit("Dungeon");
            Assert.That(ExitOpen("ToTownSquare"), Is.False);
            Read("NPC/FirstKnight");
            Read("NPC/Claude");
            Assert.That(ExitOpen("ToTownSquare"), Is.True);
            Visit("TownSquare");
            Assert.That(_progress.Step, Is.EqualTo(StoryStep.LightFire));
            Assert.That(_map.transform.Find("NPC/Baker").gameObject.activeSelf, Is.True);
            Read("Interactables/Embers");
            Assert.That(Note.IsOpen, Is.True);
            var field = Note.GetComponentInChildren<TMPro.TMP_InputField>();
            Assert.That(field.readOnly, Is.True);
            Assert.That(field.textComponent.richText, Is.False);
            Assert.That(field.text, Is.EqualTo(text));
            Note.Confirm();
            Assert.That(_progress.Step, Is.EqualTo(StoryStep.Finished));
            Visit("TownSquare");
            Assert.That(_map.transform.Find("Interactables/Embers").GetComponent<SpriteRenderer>().sprite.name,
                Is.EqualTo("Flame"));

            _progress = new StoryProgress();
            Visit("TownSquare");
            Assert.That(ExitOpen("ToShelter"), Is.False);
            Assert.That(_map.transform.Find("NPC/Baker").gameObject.activeSelf, Is.False);
            Assert.That(_map.transform.Find("Interactables/Embers").GetComponent<SpriteRenderer>().sprite.name,
                Is.EqualTo("Embers"));
        }
    }
}
