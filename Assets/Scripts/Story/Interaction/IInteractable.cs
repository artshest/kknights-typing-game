using KK.Story.Dialogue;
using UnityEngine;

namespace KK.Story.Interaction
{
    public interface IInteractable
    {
        bool Available { get; }
        Vector3 PromptPosition { get; }
        void Interact(DialogueView dialogue);
    }
}
