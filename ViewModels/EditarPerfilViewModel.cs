using Microsoft.Maui.Controls;
using PARIK.Models;
using PARIK.Services;
using System.Windows.Input;
using System.Threading.Tasks;
using Servico;

namespace PARIK.ViewModels
{
    public class EditarPerfilViewModel : BindableObject
    {
        private string _nome;
        public string Nome { get => _nome; set { _nome = value; OnPropertyChanged(); } }

        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _empresaNome;
        public string EmpresaNome { get => _empresaNome; set { _empresaNome = value; OnPropertyChanged(); } }

        public ICommand SalvarCommand { get; }
        public ICommand CancelarCommand { get; }

        private Usuario _usuarioAtual;

        public EditarPerfilViewModel()
        {
            SalvarCommand = new Command(async () => await SalvarAsync());
            CancelarCommand = new Command(async () => await CancelarAsync());

            _ = CarregarDadosAsync();
        }

        private async Task CarregarDadosAsync()
        {
            _usuarioAtual = await AuthService.GetUsuarioLogadoAsync();

            if (_usuarioAtual != null)
            {
                Nome = _usuarioAtual.Name;
                Email = _usuarioAtual.Email;
                EmpresaNome = Preferences.Get("EmpresaNome", "Sem empresa vinculada");
            }
        }

        private async Task SalvarAsync()
        {
            if (_usuarioAtual == null)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Usuário não encontrado.", "OK");
                return;
            }

            _usuarioAtual.Name = Nome;
            _usuarioAtual.Email = Email;

            try
            {
                await FirebaseOSService.AtualizarUsuarioAsync(_usuarioAtual);
                Preferences.Set("UserName", Nome);
                Preferences.Set("UserEmail", Email);

                await Application.Current.MainPage.DisplayAlert("Sucesso", "Perfil atualizado com sucesso!", "OK");
                await Application.Current.MainPage.Navigation.PopAsync();
            }
            catch
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Falha ao salvar alterações.", "OK");
            }
        }

        private async Task CancelarAsync()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
