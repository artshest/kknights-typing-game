using KK.App.Flow.Screens;
using KK.App.Timing;
using KK.App.Typing;
using KK.Core.Typing;
using System;

namespace KK.App.Flow
{
    public class TypingState : IPayloadState<LoadedText>
    {
        private readonly GameStateMachine _stateMachine;
        private readonly ITypingScreen _screen;
        private readonly ITypingInputFactory _inputFactory;
        private readonly IClock _clock;

        private LoadedText _loadedText;
        private ITypingInput _input;
        private TypingRound _round;

        public TypingState(GameStateMachine stateMachine, ITypingScreen screen, ITypingInputFactory inputFactory,
            IClock clock)
        {
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            _screen = screen ?? throw new ArgumentNullException(nameof(screen));
            _inputFactory = inputFactory ?? throw new ArgumentNullException(nameof(inputFactory));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public void Enter(LoadedText loadedText)
        {
            _loadedText = loadedText;
            var session = new TypingSession(loadedText.Text);

            _input = _inputFactory.Create()
                ?? throw new InvalidOperationException($"{nameof(ITypingInputFactory)} вернула null");

            try
            {
                _round = new TypingRound(_input, _clock, session);
                _round.Completed += HandleCompleted;
                _screen.Begin(_round);
            }
            catch
            {
                Exit();
                throw;
            }
        }

        public void Exit()
        {
            TypingRound round = _round;
            ITypingInput input = _input;
            _round = null;
            _input = null;

            try
            {
                if (round != null)
                {
                    round.Completed -= HandleCompleted;
                    _screen.End();
                }
            }
            finally
            {
                round?.Dispose();
                input?.Dispose();
            }
        }

        private void HandleCompleted(TypingResult result)
        {
            _stateMachine.Enter<ResultsState, RoundResult>(new RoundResult(result, _loadedText));
        }
    }
}
