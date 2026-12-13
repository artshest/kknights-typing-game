using System;
using KK.App.Flow;
using KK.App.Flow.Screens;

namespace KK.Bootstrap.Training
{
    public sealed class TrainingFlow : IDisposable
    {
        private readonly GameStateMachine _machine;
        private readonly TrainingMenuState _menu;
        private Action _returnToMenu;

        public TrainingFlow(GameStateMachine machine, TrainingMenuState menu, LoadingState loading,
            TypingState typing, ResultsState results, ILoadingScreen loadingScreen, IResultsScreen resultsScreen)
        {
            _machine = machine;
            _menu = menu;
            _machine.Register(menu);
            _machine.Register(loading);
            _machine.Register(typing);
            _machine.Register(results);
            loadingScreen.Hide();
            resultsScreen.Hide();
        }

        public string LastLink => _menu.LastLink;

        public void Begin(Action returnToMenu, string lastLink)
        {
            if (lastLink != null) _menu.LastLink = lastLink;
            _returnToMenu = returnToMenu;
            _menu.BackRequested += _returnToMenu;
            _machine.Enter<TrainingMenuState>();
        }

        public void Dispose()
        {
            _menu.BackRequested -= _returnToMenu;
            _returnToMenu = null;
            _machine.Exit();
        }
    }
}
