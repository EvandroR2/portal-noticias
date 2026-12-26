using PortalNoticias.ViewModels;

namespace PortalNoticias.Views;

public partial class NoticiaDetalhePage : ContentPage, IQueryAttributable
{
    private readonly NoticiaDetalheViewModel _viewModel;
    public NoticiaDetalhePage(NoticiaDetalheViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    public void ApplyQueryAttributes(IDictionary<string, object> query) =>
        _viewModel.DefinirSlug(query.TryGetValue("slug", out var slug) ? slug as string ?? "" : "");

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarAsync();
    }
}
