using PARIK.Services;
using PARIK.Views;

namespace PARIK
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new StartPage();
            _ = VerificarSessaoAsync();
        }
        private async Task VerificarSessaoAsync()
        {
            var usuario = await AuthService.GetUsuarioLogadoAsync();

            if (usuario != null)
                MainThread.BeginInvokeOnMainThread(() => MainPage = new HostButtomPage()); // usuário logado
            else
                MainThread.BeginInvokeOnMainThread(() => MainPage = new StartPage());
        }
    }
}