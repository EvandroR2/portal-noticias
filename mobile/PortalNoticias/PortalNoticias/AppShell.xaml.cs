namespace PortalNoticias
{
    public partial class AppShell : Shell
    {
        private readonly PortalNoticias.Services.NavegacaoNotificacaoService _notificacoes;
        private bool _pronto;

        public AppShell(PortalNoticias.Views.NoticiasPage noticiasPage,
            PortalNoticias.Services.NavegacaoNotificacaoService notificacoes)
        {
            _notificacoes = notificacoes;
            InitializeComponent();
            Routing.RegisterRoute(nameof(PortalNoticias.Views.NoticiaDetalhePage), typeof(PortalNoticias.Views.NoticiaDetalhePage));
            Routing.RegisterRoute(nameof(PortalNoticias.Views.NotificacoesPage), typeof(PortalNoticias.Views.NotificacoesPage));
            NoticiasContent.Content = noticiasPage;
            _notificacoes.NotificacaoPendente += (_, _) => ProcessarNotificacao();
            Loaded += (_, _) => { _pronto = true; ProcessarNotificacao(); };
        }

        private void ProcessarNotificacao()
        {
            if (!_pronto) return;
            Dispatcher.Dispatch(async () =>
            {
                try
                {
                    await _notificacoes.ProcessarAsync(async slug =>
                    {
                        // Voltar sempre retorna à lista, mesmo quando o toque vem de outra notícia.
                        await GoToAsync("//Noticias");
                        await GoToAsync(nameof(PortalNoticias.Views.NoticiaDetalhePage),
                            new ShellNavigationQueryParameters { ["slug"] = slug });
                    });
                }
                catch (Exception)
                {
                    await DisplayAlertAsync("Notificação", "Não foi possível abrir a notícia. Você pode acessá-la pela lista.", "OK");
                }
            });
        }
    }
}
