using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using PortalNoticias.Models;
using PortalNoticias.Services;

namespace PortalNoticias.ViewModels;

public sealed class NoticiaDetalheViewModel : INotifyPropertyChanged
{
    private readonly INoticiasService _service;
    private string _slug = "";
    private bool _carregando;
    private string _erro = "";
    private NoticiaDetalhe? _noticia;

    public NoticiaDetalheViewModel(INoticiasService service)
    {
        _service = service;
        TentarNovamenteCommand = new Command(async () => await CarregarAsync());
    }

    public ICommand TentarNovamenteCommand { get; }
    public NoticiaDetalhe? Noticia
    {
        get => _noticia;
        private set { _noticia = value; Notificar(); Notificar(nameof(TemNoticia)); }
    }
    public bool TemNoticia => Noticia is not null;
    public bool Carregando
    {
        get => _carregando;
        private set { _carregando = value; Notificar(); }
    }
    public string Erro
    {
        get => _erro;
        private set { _erro = value; Notificar(); Notificar(nameof(TemErro)); }
    }
    public bool TemErro => !string.IsNullOrEmpty(Erro);

    public void DefinirSlug(string slug)
    {
        _slug = slug;
        Noticia = null;
        Erro = "";
    }

    public async Task CarregarAsync()
    {
        if (Carregando || Noticia is not null) return;
        if (string.IsNullOrWhiteSpace(_slug)) { Erro = "Notícia não identificada. Volte à lista."; return; }
        Carregando = true;
        Erro = "";
        try
        {
            Noticia = await _service.ObterAsync(_slug);
            if (Noticia is null) Erro = "Esta notícia não está mais disponível. Volte à lista e atualize.";
        }
        catch (OperationCanceledException) { Erro = "O servidor demorou para responder. Tente novamente."; }
        catch (HttpRequestException) { Erro = "Não foi possível carregar a notícia. Confira sua conexão e tente novamente."; }
        catch (JsonException) { Erro = "Não foi possível ler o conteúdo recebido. Tente novamente mais tarde."; }
        finally { Carregando = false; }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notificar([CallerMemberName] string? nome = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
}
