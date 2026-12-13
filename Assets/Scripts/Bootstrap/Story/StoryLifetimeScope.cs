using System;
using KK.Story.Flow;
using KK.Story.Progress;
using KK.Story.World;
using VContainer;
using VContainer.Unity;

namespace KK.Bootstrap.Story
{
    public class StoryLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(new StoryProgress());
        }

        public void Begin(StoryStateMachine prefab, Action returnToMenu)
        {
            var session = Instantiate(prefab, transform, false);
            session.GetComponent<LocationLoader>().Initialize(Container.Resolve<StoryProgress>());
            session.Begin(returnToMenu);
        }
    }
}
