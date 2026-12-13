using KK.App.Flow.Screens;

namespace KK.App.Flow
{
    public interface IStoryState : IState { }

    public sealed class MainMenuState : IState
    {
        private readonly GameStateMachine _machine;
        private readonly IMainMenuScreen _screen;

        public MainMenuState(GameStateMachine machine, IMainMenuScreen screen)
        {
            _machine = machine;
            _screen = screen;
        }

        public void Enter()
        {
            _screen.TrainingSelected += _machine.Enter<TrainingState>;
            _screen.StorySelected += _machine.Enter<IStoryState>;
            _screen.Show();
        }

        public void Exit()
        {
            _screen.TrainingSelected -= _machine.Enter<TrainingState>;
            _screen.StorySelected -= _machine.Enter<IStoryState>;
            _screen.Hide();
        }
    }
}
