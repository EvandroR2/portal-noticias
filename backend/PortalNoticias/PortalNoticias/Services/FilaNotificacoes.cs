using Microsoft.EntityFrameworkCore;
using PortalNoticias.Data;

namespace PortalNoticias.Services;

public static class FilaNotificacoes
{
    // Chamado na mesma transação que grava a publicação. Uma linha por notícia
    // impede que editar ou despublicar/publicar novamente gere outro evento.
    public static Task RegistrarAsync(PortalNoticiasContext context, long noticiaId,
        bool habilitado, CancellationToken cancellationToken)
    {
        var estado = habilitado ? "pendente" : "ignorada";
        return context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO notificacoes_publicacao(noticia_id, estado)
            VALUES ({noticiaId}, {estado}) ON CONFLICT (noticia_id) DO NOTHING
            """, cancellationToken);
    }
}
