using PortalNoticias.Models;

namespace PortalNoticias.Services;

public interface INoticiasService
{
    Task<IReadOnlyList<NoticiaResumo>> ListarAsync(CancellationToken cancellationToken = default);
    Task<NoticiaDetalhe?> ObterAsync(string slug, CancellationToken cancellationToken = default);
}
