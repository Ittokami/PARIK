using PARIK.Models;
using PARIK.Services;
using PARIK.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{
    public class Atividade_PrincipalPageViewModel : BindableObject
    {
        public ObservableCollection<Atividade> Atividades { get; set; }

        private int _totalAbertas;
        public int TotalAbertas { get => _totalAbertas; set { _totalAbertas = value; OnPropertyChanged(); } }

        private int _totalAndamento;
        public int TotalAndamento { get => _totalAndamento; set { _totalAndamento = value; OnPropertyChanged(); } }

        private int _totalFinalizadas;
        public int TotalFinalizadas { get => _totalFinalizadas; set { _totalFinalizadas = value; OnPropertyChanged(); } }

        public ICommand NavegarCommand { get; }
        public ICommand NovaOSCommand { get; }
        public ICommand CriarEmpresaCommand { get; }

        public Atividade_PrincipalPageViewModel()
        {
            CriarEmpresaCommand = new Command(async () => await Shell.Current.GoToAsync("//EmpresaCriarPage"));

            Atividades = new ObservableCollection<Atividade>();

            NavegarCommand = new Command<string>(async (pagina) => await NavegarAsync(pagina));
            NovaOSCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Atividade_Cadastro)));

            _ = CarregarAtividadesAsync();
        }

        private async Task CarregarAtividadesAsync()
        {
            var lista = await FirebaseOSService.ObterOrdensAsync();
            Atividades.Clear();

            foreach (var item in lista)
                Atividades.Add(item);

            AtualizarTotais();
        }

        private void AtualizarTotais()
        {
            TotalAbertas = Atividades.Count(a => a.Status == "Aberta");
            TotalAndamento = Atividades.Count(a => a.Status == "Em andamento");
            TotalFinalizadas = Atividades.Count(a => a.Status == "Finalizada");
        }

        private async Task NavegarAsync(string destino)
        {
            switch (destino)
            {
                case "Cadastro":
                    await Shell.Current.GoToAsync(nameof(Atividade_Cadastro), true);
                    break;

                case "Itens":
                    await Shell.Current.GoToAsync(nameof(ControlePage), true);
                    break;

                case "Checklist":
                    await Shell.Current.GoToAsync(nameof(SetoresPage), true);
                    break;
            }
        }

        public async void Refresh()
        {
            await CarregarAtividadesAsync();
        }
    }
}