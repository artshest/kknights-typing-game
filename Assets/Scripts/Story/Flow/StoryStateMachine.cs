using System;
using KK.Story.Dialogue;
using KK.Story.Player;
using KK.Story.Progress;
using KK.Story.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KK.Story.Flow
{
    public sealed class StoryStateMachine : MonoBehaviour
    {
        public enum Phase { Exploration, Dialogue, Transition, Pause, Ending, Note }

        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _resume;
        [SerializeField] private Button _menu;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private GameObject _objective;

        [SerializeField] private NoteView _note;
        private PlayerMovement _player;
        private DialogueView _dialogue;
        private LocationLoader _loader;
        private Action _returnToMenu;
        private Phase _phase;

        public Phase Current => _note.IsOpen ? Phase.Note : _phase != Phase.Exploration ? _phase :
            _dialogue.IsOpen ? Phase.Dialogue :
            _loader.Travelling ? Phase.Transition : Phase.Exploration;

        public void Begin(Action returnToMenu)
        {
            _returnToMenu = returnToMenu;
            _player = GetComponentInChildren<PlayerMovement>();
            _dialogue = GetComponentInChildren<DialogueView>();
            _loader = GetComponent<LocationLoader>();
            _resume.onClick.AddListener(Resume);
            _menu.onClick.AddListener(ReturnToMenu);
        }

        // Изолированный запуск в редакторе работает без глобального меню.
        public bool HandleOverlay(bool escape, bool enter = false)
        {
            if (_note.IsOpen)
            {
                if (escape) _note.Cancel();
                else if (_note.IsReading && enter)
                    _note.Confirm();
                return true;
            }
            if (_returnToMenu == null) return false;
            switch (Current)
            {
                case Phase.Pause:
                    if (escape) Resume();
                    return true;
                case Phase.Ending:
                case Phase.Transition:
                    return true;
                case Phase.Dialogue:
                    return false;
                default:
                    if (!escape) return false;
                    Show(Phase.Pause);
                    return true;
            }
        }

        private void LateUpdate()
        {
            if (_returnToMenu != null && Current == Phase.Exploration &&
                _loader.Progress?.Step == StoryStep.Finished)
                Show(Phase.Ending);
        }

        private void Show(Phase phase)
        {
            _phase = phase;
            _player.SetControlEnabled(false);
            bool ending = phase == Phase.Ending;
            if (ending) _objective.SetActive(false);
            _title.text = ending ? "Город снова согрет!" : "Пауза";
            _message.text = ending ? "Спасибо за прохождение!" : "При выходе прогресс не сохранится.";
            _resume.gameObject.SetActive(!ending);
            _panel.SetActive(true);
        }

        private void Resume()
        {
            if (_phase != Phase.Pause) return;
            _panel.SetActive(false);
            _phase = Phase.Exploration;
            _player.SetControlEnabled(true);
        }

        private void ReturnToMenu() => _returnToMenu?.Invoke();

        private void OnDestroy()
        {
            if (_resume) _resume.onClick.RemoveListener(Resume);
            if (_menu) _menu.onClick.RemoveListener(ReturnToMenu);
            _returnToMenu = null;
        }
    }
}
