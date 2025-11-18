namespace PARIK.Views;

public partial class HostButtomPage : ContentPage
{
	public HostButtomPage()
	{
		InitializeComponent();
        Shell.SetNavBarIsVisible(this, false);
        LoadHomePage(); // mostra a Home por padrão
    }

    private async Task AnimateClick(View view)
    {
        await view.ScaleTo(0.9, 80, Easing.Linear);
        await view.ScaleTo(1.0, 80, Easing.Linear);
    }

    private void LoadHomePage()
    {
        ContentArea.Content = new HomePage();
    }

    private void LoadPedidosPage()
    {
        ContentArea.Content = new VitrinePage();
    }

    private void LoadForumPage()
    {
        ContentArea.Content = new ForumPage();
    }

    private void LoadMenuPage()
    {
        ContentArea.Content = new MenuPage();
    }
    private void ContaMenuPage()
    {
        ContentArea.Content = new ContaPage();
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await AnimateClick((View)sender);
        LoadHomePage();
    }

    private async void OnVitrineClicked(object sender, EventArgs e)
    {
        await AnimateClick((View)sender);
        LoadPedidosPage();
    }

    private async void OnForumClicked(object sender, EventArgs e)
    {
        await AnimateClick((View)sender);
        LoadForumPage();
    }

    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await AnimateClick((View)sender);
        LoadMenuPage();
    }

    private async void OnContaClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((View)sender);
        ContaMenuPage();
    }
}