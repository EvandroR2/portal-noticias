#if FIREBASE_NOTIFICATIONS
using Android.Gms.Tasks;
using AndroidX.Core.App;
using Firebase.Messaging;
using PortalNoticias.Services;

namespace PortalNoticias;

public sealed class NotificacoesAndroidService : INotificacoesService
{
    public bool Configurado => true;

    public async System.Threading.Tasks.Task<string> AtivarEObterTokenAsync()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33)
            && await Permissions.RequestAsync<Permissions.PostNotifications>() != PermissionStatus.Granted)
            throw new InvalidOperationException("Permissão não concedida. Você pode habilitar os avisos nas configurações do Android.");

        var context = global::Android.App.Application.Context;
        if (NotificationManagerCompat.From(context)?.AreNotificationsEnabled() != true)
            throw new InvalidOperationException("As notificações estão desativadas para este aplicativo nas configurações do Android.");

        PortalFirebaseMessagingService.CriarCanal(context);
        var listener = new TokenListener();
        // O teste pelo console usa um token FCM. Register() usa FID e exige outro fluxo.
        FirebaseMessaging.Instance.GetToken().AddOnCompleteListener(listener);
        var token = await listener.Completion.Task.WaitAsync(TimeSpan.FromSeconds(45));
        var inscricao = new InscricaoListener();
        FirebaseMessaging.Instance.SubscribeToTopic("noticias").AddOnCompleteListener(inscricao);
        await inscricao.Completion.Task.WaitAsync(TimeSpan.FromSeconds(45));
        Preferences.Default.Set("noticias-push-ativado", true);
        return token;
    }

    public async System.Threading.Tasks.Task ReativarAsync()
    {
        if (!Preferences.Default.Get("noticias-push-ativado", false)) return;
        if (NotificationManagerCompat.From(global::Android.App.Application.Context)?.AreNotificationsEnabled() != true) return;
        var inscricao = new InscricaoListener();
        FirebaseMessaging.Instance.SubscribeToTopic("noticias").AddOnCompleteListener(inscricao);
        await inscricao.Completion.Task.WaitAsync(TimeSpan.FromSeconds(45));
    }

    private sealed class InscricaoListener : Java.Lang.Object, IOnCompleteListener
    {
        public TaskCompletionSource<bool> Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public void OnComplete(global::Android.Gms.Tasks.Task task)
        {
            if (task.IsSuccessful) Completion.TrySetResult(true);
            else Completion.TrySetException(new InvalidOperationException("Não foi possível ativar os avisos de novas notícias. Tente novamente."));
        }
    }

    private sealed class TokenListener : Java.Lang.Object, IOnCompleteListener
    {
        public TaskCompletionSource<string> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void OnComplete(global::Android.Gms.Tasks.Task task)
        {
            var token = task.IsSuccessful ? task.Result?.ToString() : null;
            if (string.IsNullOrWhiteSpace(token))
                Completion.TrySetException(new InvalidOperationException("Não foi possível registrar este celular no Firebase. Confira a internet e o Google Play Services."));
            else
                Completion.TrySetResult(token);
        }
    }
}
#endif
