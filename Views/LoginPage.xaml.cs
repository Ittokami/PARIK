using PARIK.Models;
using PARIK.Services;
using Servico;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;
using Firebase.Auth;

namespace PARIK.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string email = txtEmail.Text?.Trim();
            string senha = txtSenha.Text?.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                await DisplayAlert("Erro", "Preencha todos os campos.", "OK");
                return;
            }

            try
            {
                var usuario = await AuthService.LoginAsync(email, senha);

                if (usuario == null)
                {
                    await DisplayAlert("Erro", "Usuário não encontrado ou senha incorreta.", "OK");
                    return;
                }

                Preferences.Set("UserToken", usuario.Uid);
                Preferences.Set("UserEmail", usuario.Email);
                Preferences.Set("UserName", usuario.Name ?? string.Empty);

                if (!string.IsNullOrEmpty(usuario.Name))
                    await DisplayAlert("Bem-vindo", $"Olá, {usuario.Name}!", "OK");

                // Redirecionamento padrão
                Application.Current.MainPage = new HostButtomPage();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private void Return_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new StartPage();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new CadastroPage();
        }
    }
}