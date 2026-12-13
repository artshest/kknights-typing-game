using System;
using KK.Story.Flow;
using UnityEngine;

namespace KK.Bootstrap.Story
{
    public sealed class StoryHost : IStoryHost
    {
        private readonly GameLifetimeScope _parent;
        private readonly StoryStateMachine _prefab;
        private readonly GameObject _canvas;
        private readonly GameObject _camera;
        private StoryLifetimeScope _scope;

        public StoryHost(GameLifetimeScope parent, StoryStateMachine prefab, GameObject canvas, GameObject camera)
        {
            _parent = parent;
            _prefab = prefab;
            _canvas = canvas;
            _camera = camera;
        }

        public void StartSession(Action returnToMenu)
        {
            _canvas.SetActive(false);
            _camera.SetActive(false);
            _scope = _parent.CreateChild<StoryLifetimeScope>(childScopeName: "StoryLifetimeScope");
            _scope.Begin(_prefab, returnToMenu);
        }

        public void EndSession()
        {
            if (_scope)
            {
                _scope.gameObject.SetActive(false);
                _scope.Dispose();
                _scope = null;
            }
            if (_camera) _camera.SetActive(true);
            if (_canvas) _canvas.SetActive(true);
        }
    }
}
