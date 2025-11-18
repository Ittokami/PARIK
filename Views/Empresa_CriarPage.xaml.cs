using PARIK.Services;
using PARIK.Models;

namespace PARIK.Views
{
    public partial class Empresa_CriarPage : ContentPage
    {
        public Empresa_CriarPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new HostButtomPage();
        }
    }
}
