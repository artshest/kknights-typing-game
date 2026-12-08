using KK.App.Typing;

namespace KK.App.Flow.Screens
{
    public interface ITypingScreen
    {
        // Раунд принадлежит TypingState, экран подписывается на него до End.
        void Begin(TypingRound round);
        // Не прячет набранный текст: он остаётся фоном под результатами и загрузкой
        void End();
    }
}
