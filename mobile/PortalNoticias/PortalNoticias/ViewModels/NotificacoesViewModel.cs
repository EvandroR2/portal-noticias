using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PortalNoticias.Services;

namespace PortalNoticias.ViewModels;

public sealed class NotificacoesViewModel : INotifyPropertyChanged
{
    private readonly INotificacoesService _service;
    private bool _ocupado;
    private string _mensagem;
    private string _token = "";

    public NotificacoesViewModel(INotificacoesService service)
    {
        _service = service;
        _mensagem = service.Configurado
            ? "Ative os avisos para receber notificações do portal."
            : "As notificações ainda não foram configuradas nesta versão do aplicativo.";
        AtivarCommand = new Command(async () => await AtivarAsync(), () => Configurado && !Ocupado);
        CopiarTokenCommand = new Command(async () =>
        {
            try
            {
                await Clipboard.Default.SetTextAsync(Token);
                Mensagem = "Token copiado. Use-o apenas no envio de teste do seu Firebase.";
            }
            catch (Exception) { Mensagem = "Não foi possível copiar o token. Tente novamente."; }
        }, () => MostrarToken);
    }

    public bool Configurado => _service.Configurado;
    public Command AtivarCommand { get; }
    public Command CopiarTokenCommand { get; }
    public bool Ocupado
    {
        get => _ocupado;
        private set { _ocupado = value; Notificar(); AtivarCommand.ChangeCanExecute(); }
    }
    public string Mensagem
    {
        get => _mensagem;
        private set { _mensagem = value; Notificar(); }
    }
    public string Token
    {
        get => _token;
        private set { _token = value; Notificar(); Notificar(nameof(MostrarToken)); CopiarTokenCommand.ChangeCanExecute(); }
    }
    public bool MostrarToken
    {
        get
        {
#if DEBUG
            return !string.IsNullOrWhiteSpace(Token);
#else
            return false;
#endif
        }
    }

    private async Task AtivarAsync()
    {
        if (Ocupado) return;
        Ocupado = true;
        Token = "";
        Mensagem = "Registrando este celular…";
        try
        {
            Token = await _service.AtivarEObterTokenAsync();
            Mensagem = "Avisos de novas notícias ativados neste celular.";
        }
        catch (InvalidOperationException erro) { Mensagem = erro.Message; }
        catch (TimeoutException) { Mensagem = "O registro demorou para responder. Confira sua internet e tente novamente."; }
        catch (Exception) { Mensagem = "Não foi possível ativar os avisos. Confira a conexão e tente novamente."; }
        finally { Ocupado = false; }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notificar([CallerMemberName] string? nome = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
}
