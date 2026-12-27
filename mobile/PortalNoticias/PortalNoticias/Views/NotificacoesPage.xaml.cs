using PortalNoticias.ViewModels;

namespace PortalNoticias.Views;

public partial class NotificacoesPage : ContentPage
{
    public NotificacoesPage(NotificacoesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
