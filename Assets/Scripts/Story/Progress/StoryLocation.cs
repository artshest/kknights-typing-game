using System;
using KK.Story.Dialogue;
using KK.Story.Interaction;
using KK.Story.World;
using UnityEngine;

namespace KK.Story.Progress
{
    public sealed class StoryLocation : MonoBehaviour
    {
        [Serializable]
        private struct Rule
        {
            public StoryStep From;
            public GameObject Target;
            public bool Visible;
            public Sprite Sprite;
            public DialogueData Dialogue;
            public bool CompleteOnRead;
        }

        [Serializable]
        private struct Hint
        {
            public StoryStep From;
            public string Text;
        }

        [SerializeField] private StoryStep _previewStep;
        [SerializeField] private bool _home;
        [SerializeField] private Rule[] _rules;
        [SerializeField] private Hint[] _hints;

        public StoryStep PreviewStep => _previewStep;

        public string Apply(StoryProgress progress, Action refresh)
        {
            if (_home) progress.Complete(StoryStep.ReturnHome);
            var step = progress.Step;
            // Более поздние правила переопределяют ранние для одного объекта.
            foreach (var rule in _rules)
            {
                if (step < rule.From || !rule.Target) continue;
                if (rule.Target.TryGetComponent<LocationExit>(out var exit))
                {
                    exit.enabled = rule.Visible;
                    continue;
                }
                rule.Target.SetActive(rule.Visible);
                if (rule.Sprite) rule.Target.GetComponent<SpriteRenderer>().sprite = rule.Sprite;
                if (!rule.Target.TryGetComponent<InteractableObject>(out var actor)) continue;
                actor.Configure(rule.Dialogue, rule.CompleteOnRead && rule.From == step
                    ? () => { if (progress.Complete(step)) refresh(); }
                    : null);
            }

            string hint = null;
            foreach (var item in _hints)
                if (step >= item.From) hint = item.Text;
            return hint;
        }
    }
}
