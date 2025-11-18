using Microsoft.Maui.Controls;
using PARIK.Models;
using PARIK.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{

    [QueryProperty(nameof(OrdemSelecionada), "OrdemSelecionada")]
    public class Atividade_VisualizarViewModel : BindableObject
    {
        private Atividade _ordemSelecionada;
        public Atividade OrdemSelecionada
        {
            get => _ordemSelecionada;
            set
            {
                _ordemSelecionada = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PodeReabrir));
            }
        }
        public bool PodeReabrir => Preferences.Get("UserRole", "").ToLower() == "admin";

        public ICommand ReabrirCommand { get; }

        public Atividade_VisualizarViewModel()
        {
            ReabrirCommand = new Command(async () => await ReabrirAsync(), () => PodeReabrir);
        }

        private async Task ReabrirAsync()
        {
            if (OrdemSelecionada == null)
                return;

            bool confirmar = await Application.Current.MainPage.DisplayAlert(
                "Reabrir O.S.",
                "Deseja realmente reabrir esta ordem?",
                "Sim", "Cancelar");

            if (!confirmar)
                return;

            OrdemSelecionada.Status = "Em andamento";
            OrdemSelecionada.Editavel = true;
            OrdemSelecionada.DataConclusao = null;

            await FirebaseOSService.AtualizarOSAsync(OrdemSelecionada);
            await Application.Current.MainPage.DisplayAlert("Sucesso", "Ordem reaberta com sucesso!", "OK");

            // Volta para listagem
            await Shell.Current.GoToAsync("//ListaOSPage");
        }
    }
}