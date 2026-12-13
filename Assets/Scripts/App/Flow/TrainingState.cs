using System;

namespace KK.App.Flow
{
    public interface ITrainingHost
    {
        void StartSession(Action returnToMenu);
        void EndSession();
    }

    public sealed class TrainingState : IState
    {
        private readonly GameStateMachine _machine;
        private readonly ITrainingHost _host;

        public TrainingState(GameStateMachine machine, ITrainingHost host)
        {
            _machine = machine;
            _host = host;
        }

        public void Enter() => _host.StartSession(_machine.Enter<MainMenuState>);
        public void Exit() => _host.EndSession();
    }
}
