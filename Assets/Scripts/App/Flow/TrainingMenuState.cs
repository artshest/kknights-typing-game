using KK.App.Flow.Screens;
using KK.App.Texts;
using System;

namespace KK.App.Flow
{
    public class TrainingMenuState : IState
    {
        private readonly GameStateMachine _stateMachine;
        private readonly IMenuScreen _screen;
        private readonly IArticleLinkValidator _linkValidator;

        // Живёт дольше одного входа: вернувшись в меню, игрок видит свою прошлую ссылку, а не ссылку по умолчанию
        public string LastLink { get; set; }
        public event Action BackRequested;
        private void Back() => BackRequested?.Invoke();

        public TrainingMenuState(GameStateMachine stateMachine, IMenuScreen screen, IArticleLinkValidator linkValidator, string defaultLink)
        {
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            _screen = screen ?? throw new ArgumentNullException(nameof(screen));
            _linkValidator = linkValidator ?? throw new ArgumentNullException(nameof(linkValidator));
            // Ссылки по умолчанию может не быть — тогда поле просто пустое
            LastLink = defaultLink ?? string.Empty;
        }

        public void Enter()
        {
            _screen.LibrarySelected += HandleLibrarySelected;
            _screen.BackRequested += Back;
            _screen.ArticleSelected += HandleArticleSelected;
            _screen.Show(LastLink);
        }

        public void Exit()
        {
            _screen.LibrarySelected -= HandleLibrarySelected;
            _screen.BackRequested -= Back;
            _screen.ArticleSelected -= HandleArticleSelected;
            _screen.Hide();
        }

        private void HandleLibrarySelected()
        {
            _stateMachine.Enter<LoadingState, TextSource>(TextSource.Library());
        }

        private void HandleArticleSelected(string link)
        {
            // Запоминаем и неверную ссылку: игрок исправит её, а не наберёт заново
            LastLink = link ?? string.Empty;

            if (!_linkValidator.IsValid(link))
            {
                _screen.ShowLinkError();
                return;
            }

            _stateMachine.Enter<LoadingState, TextSource>(TextSource.Article(link));
        }
    }
}
