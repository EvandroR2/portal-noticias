#if FIREBASE_NOTIFICATIONS
using Android.App;
using Android.Content;
using AndroidX.Core.App;
using Firebase.Messaging;

namespace PortalNoticias;

[Service(Exported = false)]
[IntentFilter(["com.google.firebase.MESSAGING_EVENT"])]
public sealed class PortalFirebaseMessagingService : FirebaseMessagingService
{
    public const string CanalId = "noticias";

    public static void CriarCanal(Context context)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;
        var manager = (NotificationManager?)context.GetSystemService(Context.NotificationService);
        using var canal = new NotificationChannel(CanalId, "Notícias do portal", NotificationImportance.Default)
        {
            Description = "Avisos de novas notícias publicadas no portal"
        };
        manager?.CreateNotificationChannel(canal);
    }

    public override void OnMessageReceived(RemoteMessage message)
    {
        base.OnMessageReceived(message);
        var manager = NotificationManagerCompat.From(this);
        if (manager is null || !manager.AreNotificationsEnabled()) return;
        CriarCanal(this);
        var notification = message.GetNotification();
        var titulo = notification?.Title ?? "Portal de Notícias";
        var texto = notification?.Body;
        if (string.IsNullOrWhiteSpace(texto)) return;

        using var intent = new Intent(this, typeof(MainActivity));
        intent.AddFlags(ActivityFlags.ClearTop | ActivityFlags.SingleTop);
        if (message.Data.TryGetValue("slug", out var slug)) intent.PutExtra("slug", slug);
        message.Data.TryGetValue("noticiaId", out var noticiaId);
        intent.SetData(global::Android.Net.Uri.Parse("portalnoticias://noticia/" + Uri.EscapeDataString(noticiaId ?? Guid.NewGuid().ToString("N"))));
        using var pending = PendingIntent.GetActivity(this, 0, intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
        using var builder = new NotificationCompat.Builder(this, CanalId);
        builder.SetSmallIcon(Resource.Drawable.ic_notification);
        builder.SetContentTitle(titulo);
        builder.SetContentText(texto);
        using var estilo = new NotificationCompat.BigTextStyle();
        estilo.BigText(texto);
        builder.SetStyle(estilo);
        builder.SetContentIntent(pending);
        builder.SetAutoCancel(true);
        using var aviso = builder.Build();
        if (aviso is not null)
        {
            var tag = string.IsNullOrWhiteSpace(noticiaId) ? Guid.NewGuid().ToString("N") : "noticia-" + noticiaId;
            manager.Notify(tag, 0, aviso);
        }
    }

}
#endif
