using PARIK.Models;
using PARIK.ViewModels;

namespace PARIK.Views;

public partial class Atividade_Finalizar : ContentPage
{
    public Atividade_Finalizar(Atividade ordem)
    {
        InitializeComponent();
        BindingContext = new Atividade_FinalizarViewModel(ordem);
    }
}