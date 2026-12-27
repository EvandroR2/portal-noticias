using System.Text.RegularExpressions;

namespace PortalNoticias.Services;

public sealed class NavegacaoNotificacaoService
{
    private readonly object _sync = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private string? _pendente;
    public event EventHandler? NotificacaoPendente;

    public void Receber(string? slug)
    {
        // A notificação fornece apenas um identificador, nunca uma rota/URL arbitrária.
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 2048
            || !Regex.IsMatch(slug, "\\A[a-z0-9]+(?:-[a-z0-9]+)*\\z")) return;
        lock (_sync) _pendente = slug;
        NotificacaoPendente?.Invoke(this, EventArgs.Empty);
    }

    public async Task ProcessarAsync(Func<string, Task> abrir)
    {
        if (!await _gate.WaitAsync(0)) return;
        try
        {
            while (true)
            {
                string? slug;
                lock (_sync) { slug = _pendente; _pendente = null; }
                if (slug is null) return;
                try { await abrir(slug); }
                catch
                {
                    lock (_sync) _pendente ??= slug;
                    throw;
                }
            }
        }
        finally { _gate.Release(); }
    }
}
