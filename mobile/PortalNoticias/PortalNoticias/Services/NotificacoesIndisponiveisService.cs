namespace PortalNoticias.Services;

public sealed class NotificacoesIndisponiveisService : INotificacoesService
{
    public bool Configurado => false;
    public Task<string> AtivarEObterTokenAsync() =>
        throw new InvalidOperationException("Configure o Firebase no projeto Android para habilitar as notificações.");
}
