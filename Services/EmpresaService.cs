using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Storage;
using PARIK.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PARIK.Services
{
    public static class EmpresaService
    {
        private static readonly string FirebaseUrl = "https://parik-9c2a3-default-rtdb.firebaseio.com/";
        private static readonly FirebaseClient firebase = new FirebaseClient(FirebaseUrl);


        public static class FirebaseStorageService
        {
            public static FirebaseStorage GetStorage()
            {
                return new FirebaseStorage("parik-9c2a3.appspot.com"); // <-- seu bucket
            }
        }

        // 🔹 CRIAR NOVA EMPRESA
        public static async Task<Empresa> CriarEmpresaAsync(string nomeEmpresa, string codigo, string senha, string criadoPor, bool ativo = false)
        {
            if (string.IsNullOrWhiteSpace(nomeEmpresa) || string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(senha))
                throw new ArgumentException("Todos os campos são obrigatórios.");

            var empresaId = Guid.NewGuid().ToString();

            var novaEmpresa = new Empresa
            {
                Id = empresaId,
                Nome = nomeEmpresa,
                CodigoAcesso = codigo,
                SenhaAcesso = senha,
                CriadoPor = criadoPor,
                DataCriacao = DateTime.Now,
                Ativo = ativo
            };

            await firebase.Child("Empresas").Child(empresaId).PutAsync(novaEmpresa);
            return novaEmpresa;
        }

        // 🔹 VERIFICAR ACESSO À EMPRESA (login de empresa)
        public static async Task<Empresa?> VerificarAcessoEmpresaAsync(string codigo, string senha)
        {
            var empresas = await firebase
                .Child("Empresas")
                .OnceAsync<Empresa>();

            var empresa = empresas
                .Select(e => e.Object)
                .FirstOrDefault(e => e.CodigoAcesso == codigo && e.SenhaAcesso == senha);

            if (empresa == null)
                return null;

            if (!empresa.Ativo)
                throw new Exception("Esta empresa ainda não foi liberada para acesso.");

            if (empresa.DataExpiracao.HasValue && empresa.DataExpiracao.Value < DateTime.Now)
                throw new Exception("O acesso da empresa expirou.");

            return empresa;
        }

        // 🔹 GERAR TOKEN DE CONVITE (somente admin)
        public static async Task<string> GerarInviteAsync(string empresaId)
        {
            var token = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();

            var invite = new InviteToken
            {
                Token = token,
                EmpresaId = empresaId,
                CriadoEm = DateTime.Now,
                Usado = false
            };

            await firebase
                .Child("Convites")
                .Child(token)
                .PutAsync(invite);

            return token;
        }

        // 🔹 OBTER TOKEN DE CONVITE
        public static async Task<InviteToken> ObterInviteAsync(string token)
        {
            try
            {
                var invite = await firebase
                    .Child("Convites")
                    .Child(token)
                    .OnceSingleAsync<InviteToken>();

                return invite;
            }
            catch
            {
                return null;
            }
        }
        // 🔹 MARCAR CONVITE COMO USADO
        public static async Task MarcarInviteComoUsadoAsync(string token)
        {
            try
            {
                var invite = await ObterInviteAsync(token);
                if (invite == null) return;

                invite.Usado = true;
                await firebase.Child("Convites").Child(token).PutAsync(invite);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao marcar convite como usado: " + ex.Message);
            }
        }

        public static async Task<Empresa> ObterEmpresaPorIdAsync(string id)
        {
            try
            {
                return await firebase
                    .Child("Empresas")
                    .Child(id)
                    .OnceSingleAsync<Empresa>();
            }
            catch
            {
                return null;
            }
        }

        public static async Task<List<Empresa>> ObterTodasEmpresasAsync()
        {
            var empresas = await firebase
                .Child("Empresas")
                .OnceAsync<Empresa>();

            return empresas.Select(e => e.Object).ToList();
        }

        public static async Task AtualizarStatusEmpresaAsync(string empresaId, bool ativa)
        {
            await firebase
                .Child("Empresas")
                .Child(empresaId)
                .Child("Ativo")
                .PutAsync(ativa);
        }
      
        public static async Task<bool> EmpresaExisteAsync(string empresaId)
        {
            if (string.IsNullOrEmpty(empresaId))
                return false;

            try
            {
                var empresa = await firebase
                    .Child("Empresas")
                    .Child(empresaId)
                    .OnceSingleAsync<Empresa>();

                return empresa != null;
            }
            catch
            {
                return false;
            }
        }
        
        public static async Task AtualizarEmpresaAsync(string id, object dados)
        {
            await firebase
                .Child("Empresas")
                .Child(id)
                .PatchAsync(dados);
        }
        public static async Task<bool> AdicionarEquipamentoAsync(string empresaId, Equipamento equipamento)
        {
            try
            {
                equipamento.Id = Guid.NewGuid().ToString();

                await firebase
                    .Child("Empresas")
                    .Child(empresaId)
                    .Child("Equipamentos")
                    .Child(equipamento.Id)
                    .PutAsync(equipamento);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO -> AdicionarEquipamentoAsync] {ex.Message}");
                return false;
            }
        }

        public static async Task<List<Equipamento>> BuscarEquipamentosAsync(string empresaId)
        {
            try
            {
                var result = await firebase
                    .Child("Empresas")
                    .Child(empresaId)
                    .Child("Equipamentos")
                    .OnceAsync<Equipamento>();

                return result.Select(x => x.Object).ToList();
            }
            catch
            {
                return new List<Equipamento>();
            }
        }
        public static async Task<string> UploadLogoAsync(string empresaId, byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                return null;

            try
            {
                var storage = FirebaseStorageService.GetStorage();
                using var stream = new MemoryStream(fileBytes);

                string filePath = $"empresas/{empresaId}/logo.png";

                // Upload
                var uploadTask = storage
                    .Child(filePath)
                    .PutAsync(stream);

                // Aguarda terminar
                await uploadTask;

                // URL final
                var url = await storage
                    .Child(filePath)
                    .GetDownloadUrlAsync();

                return url;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro Upload Firebase Storage: {ex.Message}");
                return null;
            }
        }
    }

    // 🔹 MODELO DE EMPRESA
    public class Empresa
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string CodigoAcesso { get; set; }
        public string SenhaAcesso { get; set; }
        public string CriadoPor { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool Ativo { get; set; }
        public DateTime? DataExpiracao { get; set; }
        public bool PrimeiroAcesso { get; set; } = true;
        public string LogoUrl { get; set; } = "";
    }

    // 🔹 MODELO DE CONVITE
    public class InviteToken
    {
        public string Token { get; set; }
        public string EmpresaId { get; set; }
        public DateTime CriadoEm { get; set; }
        public bool Usado { get; set; }
    }
}