using PARIK.Models;
using PARIK.ViewModels;
namespace PARIK.Views;

public partial class Atividade_Cadastro : ContentPage
{
    public Atividade_Cadastro()
    {
        InitializeComponent();
        BindingContext = new Atividade_CadastroViewModel();
    }
}