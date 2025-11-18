using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using PARIK.Services;

namespace PARIK.ViewModels
{
    public class Empresa_AcessoViewModel : BindableObject
    {
        private string _codigo;
        public string Codigo
        {
            get => _codigo;
            set { _codigo = value; OnPropertyChanged(); }
        }

        private string _senha;
        public string Senha
        {
            get => _senha;
            set { _senha = value; OnPropertyChanged(); }
        }

        private string _nomeNovaEmpresa;
        public string NomeNovaEmpresa
        {
            get => _nomeNovaEmpresa;
            set { _nomeNovaEmpresa = value; OnPropertyChanged(); }
        }

        public ICommand EntrarCommand { get; }
        public ICommand CriarCommand { get; }

        public Empresa_AcessoViewModel()
        {
            EntrarCommand = new Command(async () => await EntrarAsync());
            CriarCommand = new Command(async () => await CriarAsync());
        }

        private async Task EntrarAsync()
        {
            if (string.IsNullOrWhiteSpace(Codigo) || string.IsNullOrWhiteSpace(Senha))
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Informe o código e a senha da empresa.", "OK");
                return;
            }

            var empresa = await EmpresaService.VerificarAcessoEmpresaAsync(Codigo, Senha);

            if (empresa == null)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Empresa não encontrada ou senha incorreta.", "OK");
                return;
            }

            Preferences.Set("EmpresaId", empresa.Id);
            Preferences.Set("EmpresaNome", empresa.Nome);

            await Application.Current.MainPage.DisplayAlert("Sucesso", $"Bem-vindo à {empresa.Nome}!", "OK");
            await Shell.Current.GoToAsync("//PrincipalPage");
        }

        private async Task CriarAsync()
        {
            if (string.IsNullOrWhiteSpace(NomeNovaEmpresa))
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Informe o nome da empresa.", "OK");
                return;
            }

            // Gera código e senha aleatórios
            string codigo = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            string senha = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            var criadoPor = Preferences.Get("UserToken", ""); // usuário atual
            var empresa = await EmpresaService.CriarEmpresaAsync(NomeNovaEmpresa, codigo, senha, criadoPor);

            Preferences.Set("EmpresaId", empresa.Id);
            Preferences.Set("EmpresaNome", empresa.Nome);

            await Application.Current.MainPage.DisplayAlert("Sucesso", $"Empresa '{empresa.Nome}' criada!\n\nCódigo: {codigo}\nSenha: {senha}", "OK");
            await Shell.Current.GoToAsync("//PrincipalPage");
        }
    }
}