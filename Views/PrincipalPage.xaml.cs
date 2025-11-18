using PARIK;
using PARIK.Models;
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
using PARIK.ViewModels;

namespace PARIK.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]

    public partial class PrincipalPage : ContentPage
    {
        public Command AbrirNotificacoesCommand { get; }
        public Command AbrirMenuCommand { get; }
        public PrincipalPage()
        {
            InitializeComponent();        
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is Atividade_PrincipalPageViewModel vm)
                vm.Refresh();
        }
        private async void AbrirMenu_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new HostButtomPage();
        }
    }
}