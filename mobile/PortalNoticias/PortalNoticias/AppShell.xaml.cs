namespace PortalNoticias
{
    public partial class AppShell : Shell
    {
        public AppShell(PortalNoticias.Views.NoticiasPage noticiasPage)
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PortalNoticias.Views.NoticiaDetalhePage), typeof(PortalNoticias.Views.NoticiaDetalhePage));
            NoticiasContent.Content = noticiasPage;
        }
    }
}
