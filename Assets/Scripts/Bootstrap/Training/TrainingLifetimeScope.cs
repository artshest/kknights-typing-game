using KK.App.Flow;
using KK.App.Flow.Screens;
using KK.App.Texts;
using KK.Infrastructure.Texts.KKnights;
using KK.Presentation.Loading;
using KK.Presentation.Menu;
using KK.Presentation.Results;
using KK.Presentation.Typing;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace KK.Bootstrap.Training
{
    public sealed class TrainingLifetimeScope : LifetimeScope
    {
        [SerializeField] private TypingTextProviderFactory _providerFactory;
        [SerializeField] private MenuView _menuView;
        [SerializeField] private TypingView _typingView;
        [SerializeField] private ResultsView _resultsView;
        [SerializeField] private LoadStatusView _loadStatusView;
        [SerializeField] private string _defaultArticleLink;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_providerFactory).As<ITypingTextProviderFactory>();
            builder.RegisterComponent(_menuView).As<IMenuScreen>();
            builder.RegisterComponent(_typingView).As<ITypingScreen>().AsSelf();
            builder.RegisterComponent(_resultsView).As<IResultsScreen>();
            builder.RegisterComponent(_loadStatusView).As<ILoadingScreen>();
            builder.Register<KKnightsArticleLinkValidator>(Lifetime.Scoped).As<IArticleLinkValidator>();

            // Локальные переходы не меняют активный режим глобальной машины.
            builder.Register<GameStateMachine>(Lifetime.Scoped);
            builder.Register<TrainingMenuState>(Lifetime.Scoped).WithParameter("defaultLink", _defaultArticleLink);
            builder.Register<LoadingState>(Lifetime.Scoped);
            builder.Register<TypingState>(Lifetime.Scoped);
            builder.Register<ResultsState>(Lifetime.Scoped);
            builder.Register<TrainingFlow>(Lifetime.Scoped);
        }
    }
}
