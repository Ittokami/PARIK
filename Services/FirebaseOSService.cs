using Firebase.Database;
using Firebase.Database.Query;
using PARIK.Models;
using PARIK.ViewModels;
using Servico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PARIK.Services
{
    public static class FirebaseOSService
    {
        private static readonly string FirebaseUrl = "https://parik-9c2a3-default-rtdb.firebaseio.com/";
        private static readonly FirebaseClient firebase = new FirebaseClient(FirebaseUrl);

        /// <summary>
        /// Cria uma nova Ordem de Serviço no banco.
        /// </summary>
        public static async Task<bool> AdicionarOSAsync(Atividade novaOS)
        {
            try
            {
                if (novaOS == null)
                    return false;

                // Gera um ID único
                novaOS.Id = Guid.NewGuid().ToString();
                novaOS.DataCriacao = DateTime.Now;
                novaOS.Status = "Em andamento";
                novaOS.Editavel = true;

                await firebase
                    .Child("Ordens")
                    .Child(novaOS.Id)
                    .PutAsync(novaOS);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO FirebaseOSService -> AdicionarOSAsync] {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Retorna todas as ordens de serviço.
        /// </summary>
        public static async Task<List<Atividade>> ObterOrdensAsync()
        {
            try
            {
                var ordens = await firebase
                    .Child("Ordens")
                    .OnceAsync<Atividade>();

                return ordens?
                    .Select(item => item.Object)
                    .OrderByDescending(o => o.DataCriacao)
                    .ToList() ?? new List<Atividade>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO FirebaseOSService -> ObterOrdensAsync] {ex.Message}");
                return new List<Atividade>();
            }
        }

        /// <summary>
        /// Retorna uma ordem específica pelo ID.
        /// </summary>
        public static async Task<Atividade?> ObterPorIdAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return null;

                var ordem = await firebase
                    .Child("Ordens")
                    .Child(id)
                    .OnceSingleAsync<Atividade>();

                return ordem;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO FirebaseOSService -> ObterPorIdAsync] {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Atualiza uma ordem existente.
        /// </summary>
        public static async Task<bool> AtualizarOSAsync(Atividade ordem)
        {
            try
            {
                if (ordem == null || string.IsNullOrWhiteSpace(ordem.Id))
                    return false;

                await firebase
                    .Child("Ordens")
                    .Child(ordem.Id)
                    .PutAsync(ordem);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO FirebaseOSService -> AtualizarOSAsync] {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Filtra as ordens pelo status ("Em andamento", "Concluída", etc).
        /// </summary>
        public static async Task<List<Atividade>> FiltrarPorStatusAsync(string status)
        {
            try
            {
                var todas = await ObterOrdensAsync();

                return todas
                    .Where(o => string.Equals(o.Status, status, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(o => o.DataCriacao)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO FirebaseOSService -> FiltrarPorStatusAsync] {ex.Message}");
                return new List<Atividade>();
            }
        }

        /// <summary>
        /// Deleta uma ordem (somente ADM).
        /// </summary>
        public static async Task<bool> DeletarOSAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return false;

                await firebase
                    .Child("Ordens")
                    .Child(id)
                    .DeleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO FirebaseOSService -> DeletarOSAsync] {ex.Message}");
                return false;
            }
        }
        public static async Task AtualizarUsuarioAsync(Usuario usuario)
        {
            if (usuario == null || string.IsNullOrEmpty(usuario.Uid))
                return;

            await firebase
                .Child("Usuarios")
                .Child(usuario.Uid)
                .PutAsync(usuario);
        }
    }
}