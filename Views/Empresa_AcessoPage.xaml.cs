using PARIK.Services;

namespace PARIK.Views;

public partial class Empresa_AcessoPage : ContentPage
{
    public Empresa_AcessoPage()
    {
        InitializeComponent();
    }

    private async void BtnAcessar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var codigo = txtCodigo.Text?.Trim();
            var senha = txtSenha.Text?.Trim();

            var empresa = await EmpresaService.VerificarAcessoEmpresaAsync(codigo, senha);

            if (empresa == null)
            {
                await DisplayAlert("Erro", "Código ou senha incorretos.", "OK");
                return;
            }

            Preferences.Set("EmpresaId", empresa.Id);
            Preferences.Set("EmpresaNome", empresa.Nome);

            await DisplayAlert("Sucesso", $"Acesso liberado para {empresa.Nome}", "OK");
            Application.Current.MainPage = new Principal();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Acesso negado", ex.Message, "OK");
        }
    }

    private void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new HostButtomPage();
    }
}
