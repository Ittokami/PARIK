using System.Windows.Input;

namespace PARIK;

public partial class HomePage : ContentView
{
    public ICommand IrParaAcessoCommand { get; }

    public HomePage()
	{
		InitializeComponent();
        IrParaAcessoCommand = new Command(async () => await Shell.Current.GoToAsync("//Empresa_AcessoPage"));
    }

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new Principal();
    }
}