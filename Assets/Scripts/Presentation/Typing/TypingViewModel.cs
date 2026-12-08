using KK.App.Typing;
using KK.Core.Typing;
using R3;
using System;

namespace KK.Presentation.Typing
{
    public class TypingViewModel : IDisposable
    {
        public string TypingText => _round.TypingText;
        public ReadOnlyReactiveProperty<(int Index, bool HasMistake)> Cursor => _cursor;
        public ReadOnlyReactiveProperty<TypingResult> Stats => _stats;

        private readonly ReactiveProperty<(int Index, bool HasMistake)> _cursor;
        private readonly ReactiveProperty<TypingResult> _stats;
        private readonly TypingRound _round;

        public TypingViewModel(TypingRound round)
        {
            _round = round ?? throw new ArgumentNullException(nameof(round));
            _cursor = new ReactiveProperty<(int Index, bool HasMistake)>(_round.Cursor);
            _stats = new ReactiveProperty<TypingResult>(_round.GetStats());
            _round.KeystrokeProcessed += HandleKeystroke;
        }

        private void HandleKeystroke(Keystroke _, TypingResult stats)
        {
            _stats.Value = stats;
            _cursor.Value = _round.Cursor;
        }

        public void Tick()
        {
            _stats.Value = _round.GetStats();
        }

        public void Dispose()
        {
            _round.KeystrokeProcessed -= HandleKeystroke;
            _cursor.Dispose();
            _stats.Dispose();
        }
    }
}
