using Microsoft.Maui.Controls;
using PARIK.Services;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PARIK.ViewModels
{
    public class EmpresaSetupViewModel : BindableObject
    {
        private string _nomeEmpresa;
        public string NomeEmpresa
        {
            get => _nomeEmpresa;
            set { _nomeEmpresa = value; OnPropertyChanged(); }
        }

        private string _logoPreview = "empresa_placeholder.png";
        public string LogoPreview
        {
            get => _logoPreview;
            set { _logoPreview = value; OnPropertyChanged(); }
        }

        private byte[] _logoBytes;

        public ICommand SelecionarImagemCommand { get; }
        public ICommand SalvarCommand { get; }

        public EmpresaSetupViewModel()
        {
            SelecionarImagemCommand = new Command(async () => await SelecionarImagemAsync());
            SalvarCommand = new Command(async () => await SalvarAsync());

            CarregarDadosIniciais();
        }

        private void CarregarDadosIniciais()
        {
            NomeEmpresa = Preferences.Get("EmpresaNome", "");
        }

        private async Task SelecionarImagemAsync()
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images
            });

            if (result == null) return;

            var stream = await result.OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            _logoBytes = ms.ToArray();

            LogoPreview = result.FullPath;
        }

        private async Task SalvarAsync()
        {
            var empresaId = Preferences.Get("EmpresaId", null);
            if (empresaId == null) return;

            string logoUrl = await EmpresaService.UploadLogoAsync(empresaId, _logoBytes);

            await EmpresaService.AtualizarEmpresaAsync(empresaId, new
            {
                Nome = NomeEmpresa,
                LogoUrl = logoUrl,
                PrimeiroAcesso = false
            });

            Preferences.Set("EmpresaNome", NomeEmpresa);

            // ✅ Vai para o app principal
            Application.Current.MainPage = new Principal();
        }
    }
}
