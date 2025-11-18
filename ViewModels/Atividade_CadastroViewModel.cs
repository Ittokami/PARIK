using Microsoft.Maui.Controls;
using PARIK.Models;
using PARIK.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{
    public class Atividade_CadastroViewModel : BindableObject
    {
        private Atividade _novaOS = new();

        public ObservableCollection<string> TiposServico { get; }
        public ObservableCollection<Equipamento> Equipamentos { get; }

        private Equipamento _equipamentoSelecionado;
        public Equipamento EquipamentoSelecionado
        {
            get => _equipamentoSelecionado;
            set { _equipamentoSelecionado = value; OnPropertyChanged(); }
        }

        private string _tipoServico;
        public string TipoServico
        {
            get => _tipoServico;
            set { _tipoServico = value; OnPropertyChanged(); }
        }

        private string _horarioChamado;
        public string HorarioChamado
        {
            get => _horarioChamado;
            set { _horarioChamado = value; OnPropertyChanged(); }
        }

        public Atividade NovaOS
        {
            get => _novaOS;
            set { _novaOS = value; OnPropertyChanged(); }
        }

        public ICommand SalvarCommand { get; }

        public Atividade_CadastroViewModel()
        {
            TiposServico = new ObservableCollection<string>
            {
                "Mecânico",
                "Elétrico",
                "Civil",
                "Hidráulico"
            };

            Equipamentos = new ObservableCollection<Equipamento>();
            SalvarCommand = new Command(async () => await SalvarAsync());

            _ = CarregarEquipamentosAsync();
        }

        private async Task CarregarEquipamentosAsync()
        {
            var empresaId = Preferences.Get("EmpresaId", "");

            var equipamentos = await EmpresaService.BuscarEquipamentosAsync(empresaId);

            Equipamentos.Clear();
            foreach (var eq in equipamentos)
                Equipamentos.Add(eq);
        }

        private async Task SalvarAsync()
        {
            if (string.IsNullOrWhiteSpace(NovaOS.Titulo) ||
                string.IsNullOrWhiteSpace(NovaOS.Descricao))
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Preencha todos os campos.", "OK");
                return;
            }

            if (EquipamentoSelecionado == null)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Selecione um equipamento.", "OK");
                return;
            }

            // 🔹 Preenchendo dados adicionais
            NovaOS.TipoServico = this.TipoServico;
            NovaOS.HorarioChamado = this.HorarioChamado;

            NovaOS.EquipamentoId = EquipamentoSelecionado.Id;
            NovaOS.EquipamentoNome = EquipamentoSelecionado.Titulo;

            NovaOS.Status = "Em andamento";
            NovaOS.UsuarioId = Preferences.Get("UserToken", "");
            NovaOS.EmpresaId = Preferences.Get("EmpresaId", "");

            bool sucesso = await FirebaseOSService.AdicionarOSAsync(NovaOS);

            if (sucesso)
            {
                await Application.Current.MainPage.DisplayAlert("Sucesso", "Ordem criada!", "OK");
                NovaOS = new Atividade(); // limpa a tela
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Erro", "Falha ao salvar a OS.", "OK");
            }
        }
    }
}
