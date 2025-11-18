using Firebase.Auth;
using PARIK.Services;

namespace PARIK.Views;

public partial class CadastroPage : ContentPage
{
	public CadastroPage()
	{
		InitializeComponent();
	}
    private async void BtnCadastrar_Clicked(object sender, EventArgs e)
    {
        string nome = txtNome.Text?.Trim();
        string email = txtEmail.Text?.Trim();
        string senha = txtSenha.Text?.Trim();
        string confirmarSenha = txtConfirmarSenha.Text?.Trim();
        string codigoEmpresa = txtCodigoEmpresa.Text?.Trim();
        string senhaEmpresa = txtSenhaEmpresa.Text?.Trim();

        // 🔹 Validação básica
        if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(senha) || string.IsNullOrEmpty(confirmarSenha) ||
            string.IsNullOrEmpty(codigoEmpresa) || string.IsNullOrEmpty(senhaEmpresa))
        {
            await DisplayAlert("Erro", "Preencha todos os campos corretamente.", "OK");
            return;
        }

        if (senha != confirmarSenha)
        {
            await DisplayAlert("Erro", "As senhas não coincidem.", "OK");
            return;
        }

        try
        {
            // 🔹 Verifica empresa
            var empresa = await EmpresaService.VerificarAcessoEmpresaAsync(codigoEmpresa, senhaEmpresa);
            if (empresa == null)
            {
                await DisplayAlert("Erro", "Código ou senha da empresa inválidos.", "OK");
                return;
            }

            string empresaId = empresa.Id;
            string role = "user"; // ou "admin", dependendo de quem está cadastrando

            // 🔹 Cria o usuário no Firebase
            var usuario = await AuthService.RegisterAsync(email, senha, role, nome, empresaId);

            if (usuario == null)
            {
                await DisplayAlert("Erro", "Não foi possível cadastrar o usuário. Verifique as informações.", "OK");
                return;
            }

            await DisplayAlert("Sucesso", "Usuário cadastrado com sucesso!", "OK");

            // 🔹 Redireciona para o login
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Falha ao cadastrar: {ex.Message}", "OK");
        }
    }

    private void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new LoginPage();
    }
}