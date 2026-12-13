using System;
using KK.Story.Flow;

namespace KK.Bootstrap.Story
{
    public sealed class StoryHost : IStoryHost
    {
        private readonly GameLifetimeScope _parent;
        private readonly StoryStateMachine _prefab;
        private StoryLifetimeScope _scope;

        public StoryHost(GameLifetimeScope parent, StoryStateMachine prefab)
        {
            _parent = parent;
            _prefab = prefab;
        }

        public void StartSession(Action returnToMenu)
        {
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
        }
    }
}
