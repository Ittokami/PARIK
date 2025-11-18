using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using PARIK.Models;
using PARIK.Services;

namespace PARIK.ViewModels
{
    public class Atividade_FinalizarViewModel : BindableObject
    {
        private Atividade _ordemSelecionada;
        public Atividade OrdemSelecionada
        {
            get => _ordemSelecionada;
            set { _ordemSelecionada = value; OnPropertyChanged(); }
        }

        public bool PodeEditar => OrdemSelecionada?.Editavel ?? false;

        public ICommand ConcluirCommand { get; }
        public ICommand ReabrirCommand { get; }

        public Atividade_FinalizarViewModel(Atividade ordem)
        {
            OrdemSelecionada = ordem;
            ConcluirCommand = new Command(async () => await ConcluirAsync(), () => PodeEditar);
            ReabrirCommand = new Command(async () => await ReabrirAsync());
        }

        private async Task ConcluirAsync()
        {
            if (string.IsNullOrWhiteSpace(OrdemSelecionada.ObservacaoFinal))
            {
                await Application.Current.MainPage.DisplayAlert("Aviso", "Adicione uma observação antes de concluir.", "OK");
                return;
            }

            OrdemSelecionada.Status = "Concluída";
            OrdemSelecionada.DataConclusao = DateTime.Now;
            OrdemSelecionada.Editavel = false;

            await FirebaseOSService.AtualizarOSAsync(OrdemSelecionada);
            await Application.Current.MainPage.DisplayAlert("Finalizada", "Ordem concluída com sucesso!", "OK");
        }

        private async Task ReabrirAsync()
        {
            // 🔒 Permissão apenas para ADM
            string role = Preferences.Get("UserRole", "").ToLower();
            if (role != "admin")
            {
                await Application.Current.MainPage.DisplayAlert("Acesso negado", "Apenas administradores podem reabrir ordens.", "OK");
                return;
            }

            OrdemSelecionada.Status = "Em andamento";
            OrdemSelecionada.Editavel = true;
            OrdemSelecionada.DataConclusao = null;

            await FirebaseOSService.AtualizarOSAsync(OrdemSelecionada);
            await Application.Current.MainPage.DisplayAlert("Reaberta", "A O.S. foi reaberta com sucesso.", "OK");
        }
    }
}
