using KK.App.Flow;
using KK.Bootstrap.Story;
using KK.Story.Flow;
using KK.App.Flow.Screens;
using KK.App.Logging;
using KK.App.Texts;
using KK.App.Timing;
using KK.App.Typing;
using KK.Core.Texts;
using KK.Infrastructure.Input;
using KK.Infrastructure.Logging;
using KK.Infrastructure.Texts.KKnights;
using KK.Infrastructure.Timing;
using KK.Presentation.Loading;
using KK.Presentation.Menu;
using KK.Presentation.Results;
using KK.Presentation.Typing;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace KK.Bootstrap
{
    public class GameLifetimeScope : LifetimeScope
    {
        // Поля — конкретные типы, потому что Unity не сериализует поля-интерфейсы.
        // Состояния получают те же объекты уже через порты
        [Space]
        [SerializeField]
        private TypingTextProviderFactory _providerFactory;
        [SerializeField]
        private MenuView _menuView;
        [SerializeField] private MainMenuView _mainMenu;
        [SerializeField] private StoryStateMachine _storyPrefab;
        [SerializeField] private Camera _mainCamera;
        [SerializeField]
        private TypingView _typingView;
        [SerializeField]
        private ResultsView _resultsView;
        [SerializeField]
        private LoadStatusView _loadStatusView;

        [Header("Menu")]
        [SerializeField]
        [Tooltip("Ссылка, которой заполнено поле меню при запуске, например https://kknights.com/posts/5235-valor-mortis")]
        private string _defaultArticleLink;

        [Header("Normalization")]
        [SerializeField]
        [Tooltip("Заменять «ё» на «е»")]
        private bool _replaceYo = true;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent<TypingTextProviderFactory>(_providerFactory).As<ITypingTextProviderFactory>();
            builder.RegisterComponent<MenuView>(_menuView).As<IMenuScreen>();
            builder.RegisterComponent(_mainMenu).As<IMainMenuScreen>();
            builder.RegisterInstance(new StoryHost(this, _storyPrefab, _typingView.gameObject,
                _mainCamera.gameObject)).As<IStoryHost>();
            builder.Register<MainMenuState>(Lifetime.Singleton);
            builder.Register<StoryState>(Lifetime.Singleton).As<IStoryState>();
            builder.RegisterComponent<TypingView>(_typingView).As<ITypingScreen>().AsSelf();
            builder.RegisterComponent<ResultsView>(_resultsView).As<IResultsScreen>();
            builder.RegisterComponent<LoadStatusView>(_loadStatusView).As<ILoadingScreen>();

            builder.Register<UnityClock>(Lifetime.Singleton).As<IClock>();
            builder.Register<UnityAppLogger>(Lifetime.Singleton).As<IAppLogger>();
            builder.Register<TextInputHandlerFactory>(Lifetime.Singleton).As<ITypingInputFactory>();
            builder.Register<KKnightsArticleLinkValidator>(Lifetime.Singleton).As<IArticleLinkValidator>();

            builder.RegisterInstance(new TextNormalizationOptions { ReplaceYo = _replaceYo });

            builder.Register<GameStateMachine>(Lifetime.Singleton);

            builder.Register<MenuState>(Lifetime.Singleton).WithParameter("defaultLink", _defaultArticleLink);
            builder.Register<LoadingState>(Lifetime.Singleton);
            builder.Register<TypingState>(Lifetime.Singleton);
            builder.Register<ResultsState>(Lifetime.Singleton);

            builder.RegisterEntryPoint<GameFlow>();
        }
    }
}
