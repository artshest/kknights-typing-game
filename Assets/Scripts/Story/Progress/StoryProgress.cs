namespace KK.Story.Progress
{
    // Значения сериализуются в префабах локаций.
    public enum StoryStep
    {
        ReadSign = 0, WriteNote = 1, TryFire = 2, MeetScout = 3,
        MeetResidents = 4, MeetKnight = 5, StopClaude = 6,
        ReturnHome = 7, LightFire = 8, Finished = 9
    }

    public sealed class StoryProgress
    {
        public StoryStep Step { get; private set; }

        public StoryProgress(StoryStep first = StoryStep.ReadSign) => Step = first;

        public string HeroNote { get; private set; }

        public bool WriteNote(string text)
        {
            if (Step != StoryStep.WriteNote || string.IsNullOrWhiteSpace(text)) return false;
            HeroNote = text;
            Step = StoryStep.TryFire;
            return true;
        }

        public bool Complete(StoryStep expected)
        {
            if (expected == StoryStep.WriteNote || Step != expected || Step >= StoryStep.Finished) return false;
            Step++;
            return true;
        }
    }
}
