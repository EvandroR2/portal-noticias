using System.Net.Http.Json;
using System.Text.Json;
using PortalNoticias.Models;

namespace PortalNoticias.Services;

public sealed class NoticiasService(HttpClient httpClient) : INoticiasService
{
    public async Task<NoticiaDetalhe?> ObterAsync(string slug, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        using var resposta = await httpClient.GetAsync($"api/Noticias/{Uri.EscapeDataString(slug)}", cancellationToken);
        if (resposta.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        resposta.EnsureSuccessStatusCode();
        return await resposta.Content.ReadFromJsonAsync<NoticiaDetalhe>(cancellationToken)
            ?? throw new JsonException("Resposta vazia da API.");
    }

    public async Task<IReadOnlyList<NoticiaResumo>> ListarAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<NoticiaResumo>>("api/Noticias", cancellationToken)
            ?? throw new JsonException("Resposta vazia da API.");
    }
}
