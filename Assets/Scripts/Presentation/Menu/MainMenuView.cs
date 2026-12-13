using System;
using KK.App.Flow.Screens;
using UnityEngine;
using UnityEngine.UI;

namespace KK.Presentation.Menu
{
    public sealed class MainMenuView : MonoBehaviour, IMainMenuScreen
    {
        [SerializeField] private Button _training;
        [SerializeField] private Button _story;
        [SerializeField] private Button _quit;
        [SerializeField] private GameObject _trainingHeader;

        public event Action TrainingSelected;
        public event Action StorySelected;

        public void Show()
        {
            _trainingHeader.SetActive(false);
            _quit.gameObject.SetActive(Application.platform == RuntimePlatform.WindowsPlayer);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (this) gameObject.SetActive(false);
            if (_trainingHeader) _trainingHeader.SetActive(true);
        }

        private void OnEnable()
        {
            _training.onClick.AddListener(Train);
            _story.onClick.AddListener(PlayStory);
            _quit.onClick.AddListener(Quit);
        }

        private void OnDisable()
        {
            _training.onClick.RemoveListener(Train);
            _story.onClick.RemoveListener(PlayStory);
            _quit.onClick.RemoveListener(Quit);
        }

        private void Train() => TrainingSelected?.Invoke();
        private void PlayStory() => StorySelected?.Invoke();
        private void Quit() => Application.Quit();
    }
}
