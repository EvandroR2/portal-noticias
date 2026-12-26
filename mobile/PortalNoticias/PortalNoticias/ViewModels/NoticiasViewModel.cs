using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using PortalNoticias.Models;
using PortalNoticias.Services;

namespace PortalNoticias.ViewModels;

public sealed class NoticiasViewModel : INotifyPropertyChanged
{
    private readonly INoticiasService _service;
    private bool _carregando;
    private bool _carregou;
    private string _erro = "";

    public NoticiasViewModel(INoticiasService service)
    {
        _service = service;
        AtualizarCommand = new Command(async () => await CarregarAsync());
    }

    public ObservableCollection<NoticiaResumo> Noticias { get; } = [];
    public ICommand AtualizarCommand { get; }
    public bool Carregando
    {
        get => _carregando;
        private set { _carregando = value; Notificar(); Notificar(nameof(MostrarVazio)); }
    }
    public string Erro
    {
        get => _erro;
        private set { _erro = value; Notificar(); Notificar(nameof(TemErro)); Notificar(nameof(MostrarVazio)); }
    }
    public bool TemErro => !string.IsNullOrEmpty(Erro);
    public bool MostrarVazio => _carregou && !Carregando && !TemErro && Noticias.Count == 0;
    public Task InicializarAsync() => _carregou ? Task.CompletedTask : CarregarAsync();

    public async Task CarregarAsync()
    {
        if (Carregando) return;
        Carregando = true;
        Erro = "";
        try
        {
            var noticias = await _service.ListarAsync();
            Noticias.Clear();
            foreach (var noticia in noticias) Noticias.Add(noticia);
            _carregou = true;
        }
        catch (OperationCanceledException)
        {
            Erro = "O servidor demorou para responder. Tente novamente em instantes.";
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível carregar as notícias. Confira sua conexão e tente novamente.";
        }
        catch (JsonException)
        {
            Erro = "Não foi possível ler as notícias recebidas. Tente novamente mais tarde.";
        }
        finally { Carregando = false; }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notificar([CallerMemberName] string? nome = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
}
