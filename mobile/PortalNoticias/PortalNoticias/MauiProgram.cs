using Microsoft.Extensions.Logging;

namespace PortalNoticias
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri("https://portal-noticias-api-vuqg.onrender.com/"),
                Timeout = TimeSpan.FromSeconds(90)
            });
            builder.Services.AddSingleton<PortalNoticias.Services.INoticiasService, PortalNoticias.Services.NoticiasService>();
            builder.Services.AddSingleton<PortalNoticias.ViewModels.NoticiasViewModel>();
            builder.Services.AddSingleton<PortalNoticias.Views.NoticiasPage>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<PortalNoticias.Services.NavegacaoNotificacaoService>();
            builder.Services.AddTransient<PortalNoticias.ViewModels.NoticiaDetalheViewModel>();
            builder.Services.AddTransient<PortalNoticias.Views.NoticiaDetalhePage>();
#if ANDROID && FIREBASE_NOTIFICATIONS
            builder.Services.AddSingleton<PortalNoticias.Services.INotificacoesService, NotificacoesAndroidService>();
#else
            builder.Services.AddSingleton<PortalNoticias.Services.INotificacoesService, PortalNoticias.Services.NotificacoesIndisponiveisService>();
#endif
            builder.Services.AddTransient<PortalNoticias.ViewModels.NotificacoesViewModel>();
            builder.Services.AddTransient<PortalNoticias.Views.NotificacoesPage>();
            return builder.Build();
        }
    }
}
