using FirebaseAdmin.Messaging;
using Npgsql;

namespace PortalNoticias.Services;

public sealed class NotificacoesWorker(IConfiguration configuration,
    FirebaseNotificacoesSender sender, ILogger<NotificacoesWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue<bool>("Firebase:Enabled")) return;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Limita cada lote para o serviço permanecer responsivo ao encerramento.
                for (var i = 0; i < 10 && !stoppingToken.IsCancellationRequested; i++)
                    if (!await ProcessarUmAsync(stoppingToken)) break;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception erro)
            {
                // Não registra mensagens de exceção que possam conter credenciais/conexões.
                logger.LogWarning("Fila de notificações indisponível. Tipo: {Tipo}", erro.GetType().Name);
            }
            try { await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
        }
    }

    private async Task<bool> ProcessarUmAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(configuration.GetConnectionString("PortalNoticias"));
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var consulta = new NpgsqlCommand("""
            SELECT f.noticia_id, f.tentativas, n.slug, n.titulo, n.resumo, n.publicada
            FROM notificacoes_publicacao f JOIN noticias n ON n.id = f.noticia_id
            WHERE f.estado = 'pendente' AND f.proxima_tentativa_em <= now()
            ORDER BY f.proxima_tentativa_em LIMIT 1 FOR UPDATE OF f SKIP LOCKED
            """, connection, transaction);
        long id; int tentativas; string slug; string titulo; string resumo; bool publicada;
        await using (var reader = await consulta.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken)) return false;
            id = reader.GetInt64(0); tentativas = reader.GetInt32(1);
            slug = reader.GetString(2); titulo = reader.GetString(3); resumo = reader.GetString(4);
            publicada = reader.GetBoolean(5);
        }

        var estado = publicada ? "enviada" : "ignorada";
        string? erroCodigo = null;
        if (publicada)
        {
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(20));
                await sender.EnviarAsync(id, slug, titulo, resumo, timeout.Token);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception erro)
            {
                tentativas++;
                estado = tentativas >= 10 ? "falhou" : "pendente";
                erroCodigo = erro is FirebaseMessagingException firebase
                    ? firebase.MessagingErrorCode?.ToString() ?? "FirebaseMessagingException" : erro.GetType().Name;
                logger.LogWarning("Notificação {NoticiaId}: tentativa {Tentativa}, código {Codigo}", id, tentativas, erroCodigo);
            }
        }

        await using var atualizar = new NpgsqlCommand("""
            UPDATE notificacoes_publicacao SET estado = @estado, tentativas = @tentativas,
                enviado_em = CASE WHEN @estado = 'enviada' THEN now() ELSE NULL END,
                ultimo_erro = @erro, proxima_tentativa_em = @proxima
            WHERE noticia_id = @id
            """, connection, transaction);
        atualizar.Parameters.AddWithValue("id", id);
        atualizar.Parameters.AddWithValue("estado", estado);
        atualizar.Parameters.AddWithValue("tentativas", tentativas);
        atualizar.Parameters.Add("erro", NpgsqlTypes.NpgsqlDbType.Varchar).Value = (object?)erroCodigo ?? DBNull.Value;
        atualizar.Parameters.AddWithValue("proxima", DateTimeOffset.UtcNow.AddSeconds(Math.Min(3600, 30 * Math.Pow(2, tentativas))));
        await atualizar.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        if (estado == "enviada") logger.LogInformation("Notificação da notícia {NoticiaId} aceita pelo FCM.", id);
        return true;
    }
}
