using PARIK.Services;
using PARIK.Views;
using System.Windows.Input;

namespace PARIK
{
    public partial class Principal : Shell
    {
        public Command VoltarParaHostCommand { get; }

        public Principal()
        {
            InitializeComponent();

            BindingContext = this;

            VoltarParaHostCommand = new Command(async () => await VoltarParaHostAsync());

            // Rotas
            Routing.RegisterRoute(nameof(Atividade_Cadastro), typeof(Atividade_Cadastro));
            Routing.RegisterRoute(nameof(Atividade_Finalizar), typeof(Atividade_Finalizar));
            Routing.RegisterRoute(nameof(Atividade_Visualizar), typeof(Atividade_Visualizar));
            Routing.RegisterRoute(nameof(ControlePage), typeof(ControlePage));
            Routing.RegisterRoute(nameof(SetoresPage), typeof(SetoresPage));
            Routing.RegisterRoute(nameof(Empresa_AcessoPage), typeof(Empresa_AcessoPage));
            Routing.RegisterRoute(nameof(PrincipalPage), typeof(PrincipalPage));
        }

        private async Task VoltarParaHostAsync()
        {
            // Sai do Shell e volta para HostButtomPage
            Application.Current.MainPage = new HostButtomPage();
        }
    }
}
