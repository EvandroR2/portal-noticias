using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace PortalNoticias.Services;

public sealed class FirebaseNotificacoesSender(IConfiguration configuration) : IDisposable
{
    private FirebaseApp? _app;

    public Task<string> EnviarAsync(long id, string slug, string titulo, string resumo,
        CancellationToken cancellationToken)
    {
        _app ??= FirebaseApp.Create(new AppOptions
        {
            Credential = CredentialFactory.FromFile<ServiceAccountCredential>(
                configuration["Firebase:CredentialsPath"]
                    ?? throw new InvalidOperationException("Configure Firebase:CredentialsPath.")).ToGoogleCredential(),
            ProjectId = configuration["Firebase:ProjectId"]
                ?? throw new InvalidOperationException("Configure Firebase:ProjectId.")
        }, "portal-noticias-push");

        var idTexto = id.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return FirebaseMessaging.GetMessaging(_app).SendAsync(new Message
        {
            Topic = "noticias",
            Notification = new Notification { Title = titulo, Body = resumo.Length <= 180 ? resumo : resumo[..177] + "..." },
            Data = new Dictionary<string, string> { ["slug"] = slug, ["noticiaId"] = idTexto },
            Android = new AndroidConfig
            {
                CollapseKey = "noticia-" + idTexto,
                TimeToLive = TimeSpan.FromHours(24),
                Notification = new AndroidNotification
                {
                    ChannelId = "noticias", Icon = "ic_notification", Color = "#F5B800",
                    Tag = "noticia-" + idTexto
                }
            }
        }, cancellationToken);
    }

    public void Dispose() => _app?.Delete();
}
