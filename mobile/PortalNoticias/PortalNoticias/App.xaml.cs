using Microsoft.Extensions.DependencyInjection;

namespace PortalNoticias
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;
        public App(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Cria as telas após carregar os recursos compartilhados da aplicação.
            var window = new Window(_services.GetRequiredService<AppShell>());
#if WINDOWS
            window.Width = 460;
            window.Height = 800;
            window.MinimumWidth = 360;
            window.MinimumHeight = 480;
#endif
            return window;
        }
    }
}
