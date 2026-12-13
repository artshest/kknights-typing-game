using System;
using KK.App.Flow;
using VContainer;

namespace KK.Bootstrap.Training
{
    public sealed class TrainingHost : ITrainingHost
    {
        private readonly GameLifetimeScope _parent;
        private readonly TrainingLifetimeScope _prefab;
        private TrainingLifetimeScope _scope;
        private string _lastLink;

        public TrainingHost(GameLifetimeScope parent, TrainingLifetimeScope prefab)
        {
            _parent = parent;
            _prefab = prefab;
        }

        public void StartSession(Action returnToMenu)
        {
            _scope = _parent.CreateChildFromPrefab(_prefab);
            _scope.Container.Resolve<TrainingFlow>().Begin(returnToMenu, _lastLink);
        }

        public void EndSession()
        {
            if (!_scope) return;
            // Сначала отменяем загрузку и освобождаем ввод, затем отключаем фабрику и экраны.
            if (_scope.Container != null)
            {
                _lastLink = _scope.Container.Resolve<TrainingFlow>().LastLink;
                _scope.DisposeCore();
            }
            _scope.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(_scope.gameObject);
            _scope = null;
        }
    }
}
