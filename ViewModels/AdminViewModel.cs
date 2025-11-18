using Microsoft.Maui.Controls;
using PARIK.Services;
using PARIK.Views;
using System;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{
    public class AdminViewModel : BindableObject
    {
        private string _nomeEmpresa;
        public string NomeEmpresa
        {
            get => _nomeEmpresa;
            set { _nomeEmpresa = value; OnPropertyChanged(); }
        }

        private string _codigoAcesso;
        public string CodigoAcesso
        {
            get => _codigoAcesso;
            set { _codigoAcesso = value; OnPropertyChanged(); }
        }

        private string _senhaAcesso;
        public string SenhaAcesso
        {
            get => _senhaAcesso;
            set { _senhaAcesso = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Empresa> Empresas { get; set; } = new();

        public ICommand AlternarStatusCommand { get; }
        public ICommand GerarCodigoCommand { get; }
        public ICommand CriarEmpresaCommand { get; }
        public ICommand GerenciarUsuariosCommand { get; }

        public AdminViewModel()
        {
            GerarCodigoCommand = new Command(GerarCodigoESenha);
            CriarEmpresaCommand = new Command(async () => await CriarEmpresaAsync());
            AlternarStatusCommand = new Command<string>(async (empresaId) => await AlternarStatusAsync(empresaId));

            GerenciarUsuariosCommand = new Command(async () => await GerenciarUsuariosAsync());

            _ = CarregarEmpresasAsync();
        }

        private void GerarCodigoESenha()
        {
            CodigoAcesso = GerarTokenAleatorio(6).ToUpper();
            SenhaAcesso = GerarTokenAleatorio(8);
        }
        private async Task CarregarEmpresasAsync()
        {
            Empresas.Clear();
            var lista = await EmpresaService.ObterTodasEmpresasAsync();

            if (lista != null)
            {
                foreach (var emp in lista.OrderByDescending(e => e.DataCriacao))
                    Empresas.Add(emp);
            }
        }

        private async Task AlternarStatusAsync(string empresaId)
        {
            var empresa = Empresas.FirstOrDefault(e => e.Id == empresaId);
            if (empresa == null)
                return;

            var novoStatus = !empresa.Ativo;
            await EmpresaService.AtualizarStatusEmpresaAsync(empresaId, novoStatus);
            empresa.Ativo = novoStatus;
            OnPropertyChanged(nameof(Empresas));

        }

        private async Task CriarEmpresaAsync()
        {
            if (string.IsNullOrWhiteSpace(NomeEmpresa))
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Informe o nome da empresa.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(CodigoAcesso) || string.IsNullOrWhiteSpace(SenhaAcesso))
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Gere o código e a senha antes de salvar.", "OK");
                return;
            }

            var criadoPor = Preferences.Get("UserEmail", "admin@parik.com");

            var empresa = await EmpresaService.CriarEmpresaAsync(NomeEmpresa, CodigoAcesso, SenhaAcesso, criadoPor);

            if (empresa != null)
            {
                await Application.Current.MainPage.DisplayAlert("Sucesso",
                    $"Empresa criada com sucesso!\n\nCódigo: {CodigoAcesso}\nSenha: {SenhaAcesso}",
                    "OK");

                NomeEmpresa = string.Empty;
                CodigoAcesso = string.Empty;
                SenhaAcesso = string.Empty;
                Application.Current.MainPage = new HostButtomPage();
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Não foi possível criar a empresa.", "OK");
            }
        }
        private async Task GerenciarUsuariosAsync()
        {
            await Application.Current.MainPage.DisplayAlert("Em breve", "Gerenciamento de usuários ainda não implementado.", "OK");
        }

        private string GerarTokenAleatorio(int tamanho)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var resultado = new StringBuilder();
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[tamanho];
                rng.GetBytes(bytes);
                foreach (var b in bytes)
                    resultado.Append(caracteres[b % caracteres.Length]);
            }
            return resultado.ToString();
        }
    }
}
