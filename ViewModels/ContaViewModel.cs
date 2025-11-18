using Microsoft.Maui.Controls;
using PARIK.Services;
using PARIK.Views;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{
    public class ContaViewModel : BindableObject
    {
        private string _nome;
        public string Nome { get => _nome; set { _nome = value; OnPropertyChanged(); } }

        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _empresaNome;
        public string EmpresaNome { get => _empresaNome; set { _empresaNome = value; OnPropertyChanged(); } }

        private string _role;
        public string Role
        {
            get => _role;
            set
            {
                _role = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsAdmin)); // Atualiza dinamicamente a visibilidade
            }
        }

        public bool IsAdmin => Preferences.Get("UserRole", "user") == "admin";

        public ICommand LogoutCommand { get; }
        public ICommand AbrirAdminCommand { get; }

        public ContaViewModel()
        {
            LogoutCommand = new Command(Logout);
            AbrirAdminCommand = new Command(async () => await AbrirAdminAsync());

            _ = CarregarUsuarioAsync();
        }

        private async Task CarregarUsuarioAsync()
        {
            try
            {
                // 🔹 Tenta pegar o usuário atual do Firebase
                var usuario = await AuthService.GetUsuarioLogadoAsync();

                if (usuario != null)
                {
                    Nome = usuario.Name ?? "Usuário";
                    Email = usuario.Email ?? "sem email";
                    EmpresaNome = Preferences.Get("EmpresaNome", "Sem empresa vinculada");
                    Role = usuario.Role ?? "user";

                    // 🔹 Salva localmente, garantindo persistência no próximo login
                    Preferences.Set("UserName", Nome);
                    Preferences.Set("UserEmail", Email);
                    Preferences.Set("UserRole", Role);
                }
                else
                {
                    // 🔹 Caso falhe no Firebase, tenta das preferências
                    Nome = Preferences.Get("UserName", "Usuário");
                    Email = Preferences.Get("UserEmail", "sem email");
                    Role = Preferences.Get("UserRole", "user");
                    EmpresaNome = Preferences.Get("EmpresaNome", "Sem empresa vinculada");
                }
            }
            catch
            {
                Nome = "Erro ao carregar";
                Email = "-";
                EmpresaNome = "-";
                Role = "user";
            }
        }

        private void Logout()
        {
            AuthService.Logout();
            Preferences.Clear(); // 🔹 limpa todos os dados locais
            Application.Current.MainPage = new LoginPage();
        }

        private async Task AbrirAdminAsync()
        {
            try
            {
                if (!IsAdmin)
                {
                    await Application.Current.MainPage.DisplayAlert("Acesso Negado", "Somente administradores podem acessar esta área.", "OK");
                    return;
                }

            }
            catch
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Não foi possível abrir a tela de administração.", "OK");
            }
        }
    }
}
