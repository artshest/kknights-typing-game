using System;

namespace KK.App.Flow.Screens
{
    public interface IMainMenuScreen
    {
        event Action StorySelected;
        event Action TrainingSelected;
        void Show();
        void Hide();
    }
}
