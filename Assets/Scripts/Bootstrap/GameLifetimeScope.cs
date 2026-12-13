using KK.App.Flow;
using KK.Bootstrap.Story;
using KK.Bootstrap.Training;
using KK.Story.Flow;
using KK.App.Flow.Screens;
using KK.App.Logging;
using KK.App.Timing;
using KK.App.Typing;
using KK.Core.Texts;
using KK.Infrastructure.Input;
using KK.Infrastructure.Logging;
using KK.Infrastructure.Timing;
using KK.Presentation.Menu;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace KK.Bootstrap
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private MainMenuView _mainMenu;
        [SerializeField] private TrainingLifetimeScope _trainingPrefab;
        [SerializeField] private StoryStateMachine _storyPrefab;

        [Header("Normalization")]
        [SerializeField]
        [Tooltip("Заменять «ё» на «е»")]
        private bool _replaceYo = true;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_mainMenu).As<IMainMenuScreen>();
            builder.RegisterInstance(new TrainingHost(this, _trainingPrefab)).As<ITrainingHost>();
            builder.RegisterInstance(new StoryHost(this, _storyPrefab)).As<IStoryHost>();
            builder.Register<UnityClock>(Lifetime.Singleton).As<IClock>();
            builder.Register<UnityAppLogger>(Lifetime.Singleton).As<IAppLogger>();
            builder.Register<TextInputHandlerFactory>(Lifetime.Singleton).As<ITypingInputFactory>();

            builder.RegisterInstance(new TextNormalizationOptions { ReplaceYo = _replaceYo });

            builder.Register<GameStateMachine>(Lifetime.Singleton);

            builder.Register<MainMenuState>(Lifetime.Singleton);
            builder.Register<TrainingState>(Lifetime.Singleton);
            builder.Register<StoryState>(Lifetime.Singleton).As<IStoryState>();
            builder.RegisterEntryPoint<GameFlow>();
        }
    }
}
