using PortalNoticias.Services;

static void Conferir(bool condicao, string mensagem)
{
    if (!condicao) throw new Exception(mensagem);
}

// A notificação pode chegar antes de Shell/rotas existirem (inicialização fria).
var service = new NavegacaoNotificacaoService();
var abertas = new List<string>();
service.Receber("noticia-um");
await service.ProcessarAsync(slug => { abertas.Add(slug); return Task.CompletedTask; });
await service.ProcessarAsync(slug => { abertas.Add(slug); return Task.CompletedTask; });
Conferir(abertas.SequenceEqual(["noticia-um"]), "Inicialização fria deve consumir o destino apenas uma vez.");

// Slugs de push não podem fornecer URLs ou rotas Shell arbitrárias.
foreach (var slug in new[] { "", " ", "//Noticias", "https://exemplo.com", "../admin", "noticia?x=1", "noticia\n", new string('a', 2049) })
    service.Receber(slug);
await service.ProcessarAsync(slug => throw new Exception("Destino inválido foi aceito: " + slug));

// Falha de navegação não perde o destino pendente.
service.Receber("tentar-de-novo");
try { await service.ProcessarAsync(_ => throw new InvalidOperationException("Simulação")); }
catch (InvalidOperationException) { }
await service.ProcessarAsync(slug => { abertas.Add(slug); return Task.CompletedTask; });
Conferir(abertas[^1] == "tentar-de-novo", "Destino deve ser preservado após falha.");

// Um segundo toque durante a navegação aguarda; não abre duas rotas simultaneamente.
var iniciou = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var liberar = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
service.Receber("primeiro-toque");
var navegacao = service.ProcessarAsync(async slug =>
{
    abertas.Add(slug);
    if (slug == "primeiro-toque") { iniciou.SetResult(); await liberar.Task; }
});
await iniciou.Task;
service.Receber("segundo-toque");
await service.ProcessarAsync(_ => throw new Exception("Navegação concorrente indevida."));
liberar.SetResult();
await navegacao;
Conferir(abertas.TakeLast(2).SequenceEqual(["primeiro-toque", "segundo-toque"]), "Toques devem ser processados em série.");

// Antes de a UI estar pronta, o último toque prevalece.
service.Receber("antiga");
service.Receber("recente");
await service.ProcessarAsync(slug => { abertas.Add(slug); return Task.CompletedTask; });
Conferir(abertas[^1] == "recente", "O último destino pendente deve prevalecer.");

// Um destino mais novo não é sobrescrito quando a navegação anterior falha.
service.Receber("falha-antiga");
try
{
    await service.ProcessarAsync(_ =>
    {
        service.Receber("nova-noticia");
        throw new InvalidOperationException("Simulação");
    });
}
catch (InvalidOperationException) { }
await service.ProcessarAsync(slug => { abertas.Add(slug); return Task.CompletedTask; });
Conferir(abertas[^1] == "nova-noticia", "Falha antiga não deve sobrescrever um novo toque.");
Console.WriteLine("6 verificações de navegação por notificação passaram.");
