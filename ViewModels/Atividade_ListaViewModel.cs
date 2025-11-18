using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using PARIK.Models;
using PARIK.Services;

namespace PARIK.ViewModels
{
    public class Atividade_ListaViewModel : BindableObject
    {

        private ObservableCollection<Atividade> _ordens;
        public ObservableCollection<Atividade> Ordens
        {
            get => _ordens;
            set { _ordens = value; OnPropertyChanged(); }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public ICommand AtualizarCommand { get; }
        public ICommand SelecionarCommand { get; }
        public ICommand NovaOSCommand { get; }

        public Atividade_ListaViewModel()
        {
            Ordens = new ObservableCollection<Atividade>();
            AtualizarCommand = new Command(async () => await CarregarOrdensAsync());
            SelecionarCommand = new Command<Atividade>(async (os) => await SelecionarOSAsync(os));
            NovaOSCommand = new Command(async () => await Shell.Current.GoToAsync("//Atividade_Cadastro"));
            _ = CarregarOrdensAsync();
        }

        private async Task CarregarOrdensAsync()
        {
            try
            {
                IsLoading = true;
                Ordens.Clear();

                var lista = await FirebaseOSService.ObterOrdensAsync();
                foreach (var os in lista)
                    Ordens.Add(os);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SelecionarOSAsync(Atividade ordem)
        {
            if (ordem == null) return;

            // Se editável, vai pra Finalizar (Etapa 2)
            if (ordem.Editavel)
                await Shell.Current.GoToAsync($"//FinalizarOSPage", new Dictionary<string, object> { { "OrdemSelecionada", ordem } });
            else
                await Shell.Current.GoToAsync($"//VisualizarOSPage", new Dictionary<string, object> { { "OrdemSelecionada", ordem } });
        }
    }
}