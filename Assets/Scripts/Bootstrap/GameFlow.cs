using System;
using KK.App.Flow;
using VContainer.Unity;

namespace KK.Bootstrap
{
    public sealed class GameFlow : IStartable, IDisposable
    {
        private readonly GameStateMachine _machine;

        public GameFlow(GameStateMachine machine, MainMenuState menu, TrainingState training, IStoryState story)
        {
            _machine = machine;
            _machine.Register(menu);
            _machine.Register(training);
            _machine.Register(story);
        }

        public void Start() => _machine.Enter<MainMenuState>();
        public void Dispose() => _machine.Exit();
    }
}
