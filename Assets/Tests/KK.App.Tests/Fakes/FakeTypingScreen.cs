using System;
using KK.App.Flow.Screens;
using KK.App.Typing;

namespace KK.App.Tests.Fakes
{
    public class FakeTypingScreen : ITypingScreen
    {
        public Action OnEnd { get; set; }
        public TypingRound Round { get; private set; }
        public int BeginCount { get; private set; }

        public void Begin(TypingRound round)
        {
            Round = round;
            BeginCount++;
        }

        public void End()
        {
            OnEnd?.Invoke();
            Round = null;
        }
    }
}
