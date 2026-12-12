using UnityEngine;

namespace KK.Story.Dialogue
{
    [CreateAssetMenu(menuName = "KK/Story/Dialogue")]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] private string _speaker;
        [SerializeField, TextArea(2, 4)] private string[] _lines;

        public string Speaker => _speaker;
        public int Count => _lines?.Length ?? 0;
        public string this[int index] => _lines[index];
    }
}
