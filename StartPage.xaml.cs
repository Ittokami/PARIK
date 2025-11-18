using PARIK.Views;

namespace PARIK;

public partial class StartPage : ContentPage
{
	public StartPage()
	{
		InitializeComponent();
	}

    public void ButtonAdquirir_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new BaseLogin();
    }

    public void demo_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new MainPage();
    }

    public void ButtonLogin_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new LoginPage();
    }
}