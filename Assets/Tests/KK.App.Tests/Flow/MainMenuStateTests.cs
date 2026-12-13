using System;
using KK.App.Flow;
using KK.App.Flow.Screens;
using KK.App.Tests.Fakes;
using NUnit.Framework;

namespace KK.App.Tests.Flow
{
    public sealed class MainMenuStateTests
    {
        private sealed class MainScreen : IMainMenuScreen
        {
            public event Action StorySelected;
            public event Action TrainingSelected;
            public bool Visible { get; private set; }
            public void Show() => Visible = true;
            public void Hide() => Visible = false;
            public void Train() => TrainingSelected?.Invoke();
            public void Story() => StorySelected?.Invoke();
        }

        private sealed class Training : ITrainingHost
        {
            private readonly FlowTestContext _context = new();
            private Action _back;
            public FakeMenuScreen Screen => _context.MenuScreen;

            public void StartSession(Action returnToMenu)
            {
                _back = returnToMenu;
                _context.Machine.Enter<TrainingMenuState>();
                ((TrainingMenuState)_context.Machine.CurrentState).BackRequested += _back;
            }

            public void EndSession()
            {
                ((TrainingMenuState)_context.Machine.CurrentState).BackRequested -= _back;
                _context.Machine.Exit();
            }
        }

        private sealed class Episode : IStoryState
        {
            public int Starts;
            public int Exits;
            public void Enter() => Starts++;
            public void Exit() => Exits++;
        }

        [Test]
        public void RepeatedModeChanges_OnlyActiveScreenHandlesInput()
        {
            var machine = new GameStateMachine();
            var training = new Training();
            machine.Register(new TrainingState(machine, training));
            var screen = new MainScreen();
            var episode = new Episode();
            machine.Register<IStoryState>(episode);
            machine.Register(new MainMenuState(machine, screen));
            machine.Enter<MainMenuState>();
            for (int i = 1; i <= 2; i++)
            {
                screen.Train();
                Assert.That(screen.Visible, Is.False);
                Assert.That(training.Screen.IsShown, Is.True);
                screen.Story();
                Assert.That(episode.Starts, Is.EqualTo(i - 1));
                training.Screen.ClickBack();
                Assert.That(screen.Visible, Is.True);
                Assert.That(training.Screen.HasSubscribers, Is.False);
                screen.Story();
                training.Screen.ClickBack();
                Assert.That(machine.CurrentState, Is.SameAs(episode));
                Assert.That(episode.Starts, Is.EqualTo(i));
                machine.Enter<MainMenuState>();
                Assert.That(episode.Exits, Is.EqualTo(i));
            }
        }
    }
}
