using PARIK.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
namespace PARIK
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {        
        public MainPage()
        {
            InitializeComponent();
        }

        private void Parik_Clicked(object sender, EventArgs e)
        {

        }

        public async void HomePage_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new StartPage();
        }
    }
}
