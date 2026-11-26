using KK.App.Flow;
using KK.App.Flow.Screens;
using KK.App.Timing;
using KK.Presentation.Typing;
using System;
using VContainer.Unity;

namespace KK.Bootstrap
{
    public class GameFlow : IStartable, IDisposable
    {
        private readonly GameStateMachine _stateMachine;
        private readonly MenuState _menuState;
        private readonly LoadingState _loadingState;
        private readonly TypingState _typingState;
        private readonly ResultsState _resultsState;
        private readonly IMenuScreen _menuScreen;
        private readonly ILoadingScreen _loadingScreen;
        private readonly IResultsScreen _resultsScreen;
        private readonly TypingView _typingView;
        private readonly IClock _clock;

        public GameFlow(
            GameStateMachine stateMachine,
            MenuState menuState,
            LoadingState loadingState,
            TypingState typingState,
            ResultsState resultsState,
            IMenuScreen menuScreen,
            ILoadingScreen loadingScreen,
            IResultsScreen resultsScreen,
            TypingView typingView,
            IClock clock)
        {
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            _menuState = menuState ?? throw new ArgumentNullException(nameof(menuState));
            _loadingState = loadingState ?? throw new ArgumentNullException(nameof(loadingState));
            _typingState = typingState ?? throw new ArgumentNullException(nameof(typingState));
            _resultsState = resultsState ?? throw new ArgumentNullException(nameof(resultsState));
            _menuScreen = menuScreen ?? throw new ArgumentNullException(nameof(menuScreen));
            _loadingScreen = loadingScreen ?? throw new ArgumentNullException(nameof(loadingScreen));
            _resultsScreen = resultsScreen ?? throw new ArgumentNullException(nameof(resultsScreen));
            _typingView = typingView ?? throw new ArgumentNullException(nameof(typingView));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public void Start()
        {
            _menuScreen.Hide();
            _loadingScreen.Hide();
            _resultsScreen.Hide();

            _typingView.Construct(_clock);

            _stateMachine.Register(_menuState);
            _stateMachine.Register(_loadingState);
            _stateMachine.Register(_typingState);
            _stateMachine.Register(_resultsState);

            _stateMachine.Enter<MenuState>();
        }

        public void Dispose()
        {
            _stateMachine.Exit();
        }
    }
}
