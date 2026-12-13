using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using KK.App.Flow;
using KK.Bootstrap.Training;
using UnityEditor;
using KK.App.Flow.Screens;
using KK.App.Logging;
using KK.App.Texts;
using KK.App.Timing;
using KK.App.Typing;
using KK.Core.Texts;
using KK.Presentation.Typing;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace KK.Bootstrap.Tests
{
    public class GameLifetimeScopeTests
    {
        private Scene _scene;
        private GameLifetimeScope _scope;
        private TrainingLifetimeScope _training;

        private TrainingFlow StartTraining(ITypingTextProviderFactory provider = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Training/TrainingMode.prefab");
            _training = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, _scene)).GetComponent<TrainingLifetimeScope>();
            using (LifetimeScope.EnqueueParent(_scope))
            using (LifetimeScope.Enqueue(builder =>
            {
                if (provider != null) builder.RegisterInstance<ITypingTextProviderFactory>(provider);
            }))
                _training.Build();
            var flow = _training.Container.Resolve<TrainingFlow>();
            flow.Begin(() => { }, null);
            return flow;
        }

        [SetUp]
        public void SetUp()
        {
            // Проверяем настоящие регистрации и сериализованные ссылки, не копируя Configure в тест.
            _scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/SampleScene.unity");
            var scopes = _scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<GameLifetimeScope>(true)).ToArray();
            Assert.That(scopes, Has.Length.EqualTo(1));
            _scope = scopes[0];
            _scope.Build();
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                _training?.DisposeCore();
                _scope?.DisposeCore();
            }
            finally
            {
                if (_scene.IsValid())
                    EditorSceneManager.ClosePreviewScene(_scene);
            }
        }

        [Test]
        public void Build_ResolvesGameFlowDependenciesAndSceneComponents()
        {
            var container = _scope.Container;
            var entryPoints = container.Resolve<IReadOnlyList<IStartable>>();
            Assert.That(entryPoints.Count, Is.EqualTo(1));
            Assert.That(entryPoints[0], Is.TypeOf<GameFlow>());

            Type[] singletonTypes =
            {
                typeof(GameStateMachine), typeof(MainMenuState), typeof(IStoryState), typeof(TrainingState),
                typeof(IClock), typeof(IAppLogger),
                typeof(ITypingInputFactory)
            };
            foreach (var type in singletonTypes)
            {
                var instance = container.Resolve(type);
                Assert.That(instance, Is.Not.Null, type.Name);
                Assert.That(container.Resolve(type), Is.SameAs(instance), type.Name);
            }

            Assert.That(container.Resolve<IMainMenuScreen>(), Is.Not.Null);
            Assert.That(container.TryResolve<IMenuScreen>(out _), Is.False);
            Assert.That(container.TryResolve<ITypingTextProviderFactory>(out _), Is.False);
            Assert.That(_scene.GetRootGameObjects().Any(o => o.GetComponentInChildren<TypingView>(true)), Is.False);
            var global = container.Resolve<GameStateMachine>();
            StartTraining();
            container = _training.Container;
            var local = container.Resolve<GameStateMachine>();
            Assert.That(local, Is.Not.SameAs(global));
            Assert.That(local.CurrentState, Is.SameAs(container.Resolve<TrainingMenuState>()));
            Assert.That(container.Resolve<IArticleLinkValidator>(), Is.Not.Null);
            Type[] screenPorts =
            {
                typeof(IMenuScreen), typeof(ILoadingScreen), typeof(ITypingScreen),
                typeof(IResultsScreen), typeof(ITypingTextProviderFactory)
            };
            foreach (var port in screenPorts)
            {
                var component = container.Resolve(port) as Component;
                Assert.That(component, Is.Not.Null, port.Name);
                Assert.That(component.gameObject.scene, Is.EqualTo(_scene), port.Name);
            }

            Assert.That(container.Resolve<ITypingScreen>(), Is.SameAs(container.Resolve<TypingView>()));
            Assert.That(container.Resolve<TextNormalizationOptions>(), Is.Not.Null);
        }

        [Test]
        public void StartAndDispose_EnterMenuAndExitSharedStateMachine()
        {
            var container = _scope.Container;
            var machine = container.Resolve<GameStateMachine>();
            var menu = (Component)container.Resolve<IMainMenuScreen>();
            var entryPoint = container.Resolve<IReadOnlyList<IStartable>>().Single();

            entryPoint.Start();

            Assert.That(machine.CurrentState, Is.SameAs(container.Resolve<MainMenuState>()));
            Assert.That(menu.gameObject.activeSelf, Is.True);

            _scope.DisposeCore();

            Assert.That(machine.CurrentState, Is.Null);
            Assert.That(menu.gameObject.activeSelf, Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Dispose_WhileLoading_CancelsRequestAndIgnoresLateText(bool ignoreCancellation)
        {
            // Подменяем только внешний источник, сохраняя настоящие GameFlow, состояния и экраны.
            using var provider = new PendingArticleProvider(ignoreCancellation);
            StartTraining(provider);
            var container = _training.Container;
            var machine = container.Resolve<GameStateMachine>();
            var loadingScreen = (Component)container.Resolve<ILoadingScreen>();
            var source = TextSource.Article("https://kknights.com/posts/5235-valor-mortis");

            machine.Enter<LoadingState, TextSource>(source);

            Assert.That(provider.RequestedSource, Is.EqualTo(source));
            Assert.That(provider.LastToken.CanBeCanceled, Is.True);
            Assert.That(provider.LastToken.IsCancellationRequested, Is.False);
            Assert.That(loadingScreen.gameObject.activeSelf, Is.True);
            Assert.That(machine.CurrentState, Is.SameAs(container.Resolve<LoadingState>()));

            _training.DisposeCore();

            Assert.That(provider.LastToken.IsCancellationRequested, Is.True);
            Assert.That(machine.CurrentState, Is.Null);
            Assert.That(loadingScreen.gameObject.activeSelf, Is.False);

            // Даже источник, проигнорировавший отмену, не должен запустить набор после Dispose.
            provider.Complete("Поздний ответ статьи");

            Assert.That(machine.CurrentState, Is.Null);
            Assert.That(loadingScreen.gameObject.activeSelf, Is.False);
        }

        private sealed class PendingArticleProvider : ITypingTextProviderFactory, ITypingTextProvider, IDisposable
        {
            private readonly bool _ignoreCancellation;
            private readonly UniTaskCompletionSource<string> _completion = new();
            private CancellationTokenRegistration _registration;

            public TextSource RequestedSource { get; private set; }
            public CancellationToken LastToken { get; private set; }

            public PendingArticleProvider(bool ignoreCancellation)
            {
                _ignoreCancellation = ignoreCancellation;
            }

            public ITypingTextProvider Create(TextSource source)
            {
                RequestedSource = source;
                return this;
            }

            public UniTask<string> GetTextAsync(CancellationToken ct = default)
            {
                LastToken = ct;
                if (!_ignoreCancellation)
                    _registration = ct.Register(() => _completion.TrySetCanceled(ct));
                return _completion.Task;
            }

            public void Complete(string text) => _completion.TrySetResult(text);

            public void Dispose() => _registration.Dispose();
        }
    }
}
