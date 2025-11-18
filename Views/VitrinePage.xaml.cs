namespace PARIK.Views;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

public partial class VitrinePage : ContentView
{
	public VitrinePage()
	{
		InitializeComponent();
	}
    private async void OnCategoriaTapped(object sender, TappedEventArgs e)
    {
        string categoria = e.Parameter.ToString();

        // Reset cores
        ResetCategoriaCores();

        // Define a cor do selecionado
        switch (categoria)
        {
            case "todos":
                BtnTodos.BackgroundColor = Color.FromArgb("#470b0b");
                break;
            case "servicos":
                BtnServicos.BackgroundColor = Color.FromArgb("#470b0b");
                break;
            case "produtos":
                BtnProdutos.BackgroundColor = Color.FromArgb("#470b0b");
                break;
        }

        // Atualiza os botões dinâmicos
        await AtualizarBotoesAsync(categoria);
    }

    private void ResetCategoriaCores()
    {
        BtnTodos.BackgroundColor = Color.FromArgb("#F5F5F5");
        BtnServicos.BackgroundColor = Color.FromArgb("#F5F5F5");
        BtnProdutos.BackgroundColor = Color.FromArgb("#F5F5F5");
    }

    private async Task AtualizarBotoesAsync(string categoria)
    {
        // Animação de saída
        if (DynamicButtonsArea.IsVisible)
        {
            await DynamicButtonsArea.FadeTo(0, 150);
            DynamicButtonsArea.IsVisible = false;
        }

        // Limpa os botões antigos
        DynamicButtonsArea.Children.Clear();

        // Cria novos conforme categoria
        switch (categoria)
        {
            case "todos":
                AdicionarBotao("icon_add.png", "Adicionar");
                AdicionarBotao("icon_edit.png", "Editar");
                AdicionarBotao("icon_delete.png", "Excluir");
                break;

            case "servicos":
                AdicionarBotao("icon_tools.png", "Ferramentas");
                AdicionarBotao("icon_calendar.png", "Agenda");
                AdicionarBotao("icon_report.png", "Relatórios");
                break;

            case "produtos":
                AdicionarBotao("icon_box.png", "Estoque");
                AdicionarBotao("icon_delivery.png", "Entregas");
                AdicionarBotao("icon_price.png", "Valores");
                break;
        }

        // Exibe com animação
        DynamicButtonsArea.IsVisible = true;
        DynamicButtonsArea.Opacity = 0;
        await DynamicButtonsArea.FadeTo(1, 250, Easing.CubicInOut);
    }

    private void AdicionarBotao(string imagem, string tooltip)
    {
        var button = new ImageButton
        {
            Source = imagem,
            HeightRequest = 45,
            WidthRequest = 45,
            BackgroundColor = Colors.Transparent,
            CommandParameter = tooltip
        };

        button.Clicked += (s, e) =>
        {
            Application.Current.MainPage.DisplayAlert("Ação", $"Você clicou em: {tooltip}", "OK");
        };

        DynamicButtonsArea.Children.Add(button);
    }
}