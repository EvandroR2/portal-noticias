using PortalNoticias.ViewModels;

namespace PortalNoticias.Views;

public partial class NoticiasPage : ContentPage
{
    private readonly NoticiasViewModel _viewModel;
    private bool _navegando;

    private async void AbrirNotificacoes(object? sender, EventArgs e)
    {
        if (_navegando) return;
        _navegando = true;
        try { await Shell.Current.GoToAsync(nameof(NotificacoesPage)); }
        catch (Exception) { await DisplayAlertAsync("Notificações", "Não foi possível abrir esta tela. Tente novamente.", "OK"); }
        finally { _navegando = false; }
    }

    private async void AoSelecionarNoticia(object? sender, SelectionChangedEventArgs e)
    {
        if (_navegando || e.CurrentSelection.FirstOrDefault() is not PortalNoticias.Models.NoticiaResumo noticia) return;
        _navegando = true;
        try
        {
            if (sender is CollectionView lista) lista.SelectedItem = null;
            await Shell.Current.GoToAsync(nameof(NoticiaDetalhePage),
                new ShellNavigationQueryParameters { ["slug"] = noticia.Slug });
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Notícia", "Não foi possível abrir a notícia. Tente novamente.", "OK");
        }
        finally { _navegando = false; }
    }
    public NoticiasPage(NoticiasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InicializarAsync();
    }
}
