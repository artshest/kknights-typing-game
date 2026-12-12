using KK.Story.Player;
using TMPro;
using UnityEngine;

namespace KK.Story.Dialogue
{
    public sealed class DialogueView : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _speaker;
        [SerializeField] private TMP_Text _body;
        [SerializeField] private TMP_Text _hint;
        private DialogueData _data;
        private int _index;
        private System.Action _onRead;

        public bool IsOpen => _data != null;

        public void Open(DialogueData data, System.Action onRead = null)
        {
            if (IsOpen || !data || data.Count == 0) return;
            _player.SetControlEnabled(false);
            _data = data;
            _onRead = onRead;
            _index = 0;
            _speaker.text = data.Speaker;
            _panel.SetActive(true);
            RenderLine();
        }

        public void Advance()
        {
            if (!IsOpen) return;
            if (++_index < _data.Count)
            {
                RenderLine();
                return;
            }
            var completed = _onRead;
            Close();
            completed?.Invoke();
        }

        private void RenderLine()
        {
            _body.text = _data[_index];
            _hint.text = _index + 1 == _data.Count ? "E  Закрыть" : "E  Далее";
        }

        public void Close()
        {
            if (!IsOpen) return;
            _data = null;
            _onRead = null;
            _panel.SetActive(false);
            if (_player) _player.SetControlEnabled(true);
        }

        private void OnDisable() => Close();
    }
}
