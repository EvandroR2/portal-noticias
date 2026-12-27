using Android.App;
using Android.Content.PM;
using Android.OS;

namespace PortalNoticias
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
#if FIREBASE_NOTIFICATIONS
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            PortalFirebaseMessagingService.CriarCanal(this);
            ProcessarNotificacao(Intent);
            _ = ReativarInscricaoAsync();
        }

        protected override void OnNewIntent(global::Android.Content.Intent? intent)
        {
            base.OnNewIntent(intent);
            ProcessarNotificacao(intent);
        }

        private static void ProcessarNotificacao(global::Android.Content.Intent? intent)
        {
            var slug = intent?.GetStringExtra("slug");
            if (string.IsNullOrWhiteSpace(slug)) return;
            var service = IPlatformApplication.Current?.Services
                .GetService<PortalNoticias.Services.NavegacaoNotificacaoService>();
            service?.Receber(slug);
            intent?.RemoveExtra("slug");
        }

        private static async System.Threading.Tasks.Task ReativarInscricaoAsync()
        {
            try
            {
                if (IPlatformApplication.Current?.Services.GetService<PortalNoticias.Services.INotificacoesService>()
                    is NotificacoesAndroidService service) await service.ReativarAsync();
            }
            catch (Exception) { /* Falha de inscrição não impede a leitura. Pode tentar pelo botão. */ }
        }
#endif
    }
}
