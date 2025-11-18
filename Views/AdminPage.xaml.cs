using PARIK.Services;

namespace PARIK.Views;

public partial class AdminPage : ContentView
{
    public AdminPage()
    {
        InitializeComponent();
    }

    private void CriarClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new Empresa_CriarPage();
    }
}
