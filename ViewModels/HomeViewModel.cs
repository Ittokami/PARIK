using Microsoft.Maui.Controls;
using PARIK.Services;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{
    public partial class HomeViewModel : BindableObject
    {
        private string _empresaNomeExibicao;
        public string EmpresaNomeExibicao
        {
            get => _empresaNomeExibicao;
            set { _empresaNomeExibicao = value; OnPropertyChanged(); }
        }

        private string _empresaDescricao;
        public string EmpresaDescricao
        {
            get => _empresaDescricao;
            set { _empresaDescricao = value; OnPropertyChanged(); }
        }
        private string _empresaLogoUrl;
        public string EmpresaLogoUrl
        {
            get => _empresaLogoUrl;
            set { _empresaLogoUrl = value; OnPropertyChanged(); }
        }

        private bool _podeCriarAcesso;
        public bool PodeCriarAcesso
        {
            get => _podeCriarAcesso;
            set { _podeCriarAcesso = value; OnPropertyChanged(); }
        }

        public bool PossuiEmpresa => !string.IsNullOrEmpty(Preferences.Get("EmpresaId", null));

        public ICommand CriarAcessoCommand { get; }

        public ICommand GerirVitrine { get; }

        public ICommand EmpresaCommand { get; }

        public HomeViewModel()
        {
            EmpresaNomeExibicao = "Carregando...";
            EmpresaDescricao = "Verificando informações da empresa...";
            PodeCriarAcesso = false;

            GerirVitrine = new Command(async () => await GerirVitrineAsync());
            CriarAcessoCommand = new Command(async () => await IrParaCriarAcessoAsync());
            EmpresaCommand = new Command(async () => await AcessarEmpresaAsync());

            // 🔹 Inicia a validação da empresa
            _ = VerificarEmpresaAsync();
        }

        private async Task VerificarEmpresaAsync()
        {
            try
            {
                var empresaId = Preferences.Get("EmpresaId", null);

                if (string.IsNullOrEmpty(empresaId))
                {
                    EmpresaNomeExibicao = "Nenhuma empresa vinculada";
                    EmpresaDescricao = "Clique para acessar o painel de sua empresa.";
                    EmpresaLogoUrl = "pariklogo_w.png"; // ícone padrão
                    PodeCriarAcesso = true;
                    return;
                }

                // Buscar Dados da Empresa
                var empresa = await EmpresaService.ObterEmpresaPorIdAsync(empresaId);

                if (empresa == null)
                {
                    // Empresa apagada no Firebase → reset
                    Preferences.Remove("EmpresaId");
                    Preferences.Remove("EmpresaNome");

                    EmpresaNomeExibicao = "Nenhuma empresa vinculada";
                    EmpresaDescricao = "Clique para acessar o painel de sua empresa.";
                    EmpresaLogoUrl = "pariklogo_w.png";
                    PodeCriarAcesso = true;
                }
                else
                {
                    // Empresa existe
                    EmpresaNomeExibicao = empresa.Nome ?? "Empresa vinculada";
                    EmpresaDescricao = empresa.Ativo == true
                                            ? "Acesse o painel da sua empresa."
                                            : "Aguardando ativação do administrador.";

                    EmpresaLogoUrl = string.IsNullOrEmpty(empresa.LogoUrl)
                                        ? "pariklogo_w.png"
                                        : empresa.LogoUrl;

                    PodeCriarAcesso = false;
                }
            }
            catch
            {
                EmpresaNomeExibicao = "Erro ao carregar";
                EmpresaDescricao = "Verifique sua conexão e tente novamente.";
                EmpresaLogoUrl = "pariklogo_w.png";
                PodeCriarAcesso = true;
            }
            
        }

        private async Task IrParaCriarAcessoAsync()
        {
            try
            {
                Application.Current.MainPage = new Views.Empresa_AcessoPage();
            }
            catch
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Não foi possível abrir a tela de acesso à empresa.", "OK");
            }
        }

        private async Task GerirVitrineAsync()
        {
            await Application.Current.MainPage.DisplayAlert("Em breve", "Gerenciamento de Vitrine ainda não implementado.", "OK");
        }

        private async Task AcessarEmpresaAsync()
        {
            var empresaId = Preferences.Get("EmpresaId", null);

            if (string.IsNullOrEmpty(empresaId))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Acesso restrito",
                    "Cadastre ou vincule uma empresa primeiro.",
                    "OK"
                );
                return;
            }

            // 🔍 Consulta empresa no Firebase
            var empresa = await EmpresaService.ObterEmpresaPorIdAsync(empresaId);

            if (empresa == null)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Erro",
                    "Empresa não encontrada. Tente vincular novamente.",
                    "OK"
                );

                Preferences.Remove("EmpresaId");
                Preferences.Remove("EmpresaNome");
                return;
            }

            if (Shell.Current == null)
            {
                Application.Current.MainPage = new Principal();
            }

            // ✅ Se for o primeiro acesso → ir para a tela de configuração inicial
            if (empresa.PrimeiroAcesso == true)
            {
                await Shell.Current.GoToAsync("//EmpresaSetupPage");
                return;
            }

            // ✅ Empresa já configurada → abrir app normalmente
            await Shell.Current.GoToAsync("///PrincipalPage");
        }
    }
}
