using System;
using KK.Story.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KK.Story.Dialogue
{
    public sealed class NoteView : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_InputField _input;
        [SerializeField] private TMP_Text _counter;
        [SerializeField] private Button _confirm;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Button _cancel;
        private Action<string> _accept;
        private Vector2 _writePosition;

        public bool IsReading => IsOpen && _input.readOnly;
        public bool IsOpen => _accept != null;

        private void Awake()
        {
            _writePosition = ((RectTransform)_confirm.transform).anchoredPosition;
            _confirm.onClick.AddListener(Confirm);
            _cancel.onClick.AddListener(Cancel);
            _input.onValueChanged.AddListener(Refresh);
            _input.onSubmit.AddListener(Submit);
        }

        public void Write(Action<string> accept) => Open(null, accept);
        public void Read(string text, Action done) => Open(text, _ => done());

        private void Open(string text, Action<string> accept)
        {
            if (IsOpen) return;
            bool reading = text != null;
            _accept = accept;
            _player.SetControlEnabled(false);
            _title.text = reading ? "Жители читают вашу записку" : "Ваша записка";
            _label.text = reading ? "Далее" : "Сложить";
            var button = (RectTransform)_confirm.transform;
            button.anchoredPosition = reading ? new Vector2(0, _writePosition.y) : _writePosition;
            _cancel.gameObject.SetActive(!reading);
            _input.readOnly = reading;
            _input.SetTextWithoutNotify(text ?? string.Empty);
            _panel.SetActive(true);
            Refresh(_input.text);
            if (Application.isPlaying && !reading) _input.ActivateInputField();
        }

        private void Refresh(string text)
        {
            _confirm.interactable = !string.IsNullOrWhiteSpace(text);
            _counter.text = _input.readOnly ? "Пекарь и разведчик читают вслух." :
                $"{text.Length} / {_input.characterLimit}";
        }

        private void Submit(string text)
        {
            if (!_input.wasCanceled) Confirm();
        }

        public void Confirm()
        {
            if (!IsOpen || string.IsNullOrWhiteSpace(_input.text)) return;
            var accept = _accept;
            string text = _input.text;
            Close();
            accept(text);
        }

        public void Cancel()
        {
            if (!IsOpen) return;
            if (_input.readOnly) Confirm();
            else Close();
        }

        private void Close()
        {
            _accept = null;
            _panel.SetActive(false);
            _input.SetTextWithoutNotify(string.Empty);
            _player.SetControlEnabled(true);
        }

        private void OnDisable()
        {
            if (IsOpen) Close();
        }

        private void OnDestroy()
        {
            if (_confirm) _confirm.onClick.RemoveListener(Confirm);
            if (_cancel) _cancel.onClick.RemoveListener(Cancel);
            if (!_input) return;
            _input.onValueChanged.RemoveListener(Refresh);
            _input.onSubmit.RemoveListener(Submit);
        }
    }
}
