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
            var context = new FlowTestContext();
            var machine = context.Machine;
            var screen = new MainScreen();
            var episode = new Episode();
            machine.Register<IStoryState>(episode);
            machine.Register(new MainMenuState(machine, screen));
            machine.Enter<MainMenuState>();
            for (int i = 1; i <= 2; i++)
            {
                screen.Train();
                Assert.That(screen.Visible, Is.False);
                Assert.That(context.MenuScreen.IsShown, Is.True);
                screen.Story();
                Assert.That(episode.Starts, Is.EqualTo(i - 1));
                context.MenuScreen.ClickBack();
                Assert.That(screen.Visible, Is.True);
                Assert.That(context.MenuScreen.HasSubscribers, Is.False);
                screen.Story();
                context.MenuScreen.ClickBack();
                Assert.That(machine.CurrentState, Is.SameAs(episode));
                Assert.That(episode.Starts, Is.EqualTo(i));
                machine.Enter<MainMenuState>();
                Assert.That(episode.Exits, Is.EqualTo(i));
            }
        }
    }
}
