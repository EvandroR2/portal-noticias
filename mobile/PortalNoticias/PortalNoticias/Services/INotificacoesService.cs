namespace PortalNoticias.Services;

public interface INotificacoesService
{
    bool Configurado { get; }
    Task<string> AtivarEObterTokenAsync();
}
