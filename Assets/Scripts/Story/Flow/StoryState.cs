using System;
using KK.App.Flow;

namespace KK.Story.Flow
{
    public interface IStoryHost
    {
        void StartSession(Action returnToMenu);
        void EndSession();
    }

    public sealed class StoryState : IStoryState
    {
        private readonly IStoryHost _host;
        private readonly GameStateMachine _machine;

        public StoryState(IStoryHost host, GameStateMachine machine)
        {
            _host = host;
            _machine = machine;
        }

        public void Enter() => _host.StartSession(_machine.Enter<MainMenuState>);
        public void Exit() => _host.EndSession();
    }
}
