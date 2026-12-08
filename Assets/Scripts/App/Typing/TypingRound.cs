using System;
using KK.App.Timing;
using KK.Core.Typing;

namespace KK.App.Typing
{
    public sealed class TypingRound : IDisposable
    {
        private readonly ITypingInput _input;
        private readonly IClock _clock;
        private readonly TypingSession _session;

        public string TypingText => _session.TypingText;
        public (int Index, bool HasMistake) Cursor { get; private set; }

        public event Action<Keystroke, TypingResult> KeystrokeProcessed;
        public event Action<TypingResult> Completed;

        public TypingRound(ITypingInput input, IClock clock, TypingSession session)
        {
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _session = session ?? throw new ArgumentNullException(nameof(session));

            var keystrokes = _session.Keystrokes;
            Cursor = (_session.CurrentIndex, keystrokes.Count > 0 && !keystrokes[^1].IsCorrect);
            _input.OnTextInput += HandleTextInput;
        }

        public TypingResult GetStats() => _session.GetResult(_clock.Now);

        private void HandleTextInput(char input)
        {
            TimeSpan now = _clock.Now;
            if (!_session.TryType(input, now, out Keystroke keystroke))
                return;

            Cursor = (_session.CurrentIndex, !keystroke.IsCorrect);
            TypingResult stats = _session.GetResult(now);
            KeystrokeProcessed?.Invoke(keystroke, stats);

            // Обработчик Completed может сразу освободить раунд и ввод.
            if (_session.IsCompleted)
                Completed?.Invoke(stats);
        }

        public void Dispose()
        {
            _input.OnTextInput -= HandleTextInput;
        }
    }
}
