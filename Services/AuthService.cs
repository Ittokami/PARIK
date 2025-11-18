using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using PARIK.Models;
using PARIK.Services;
using Servico;
using System;
using System.Threading.Tasks;

namespace PARIK.Services
{
    public static class AuthService
    {
        private static readonly string ApiKey = "AIzaSyDg8q1wN6zSVtHAbh5aQW6t-FE3PWDOnvc";
        private static readonly string FirebaseUrl = "https://parik-9c2a3-default-rtdb.firebaseio.com/";

        private static readonly FirebaseAuthClient authClient = new FirebaseAuthClient(new FirebaseAuthConfig
        {
            ApiKey = ApiKey,
            AuthDomain = "parik-9c2a3.firebaseapp.com",
            Providers = new FirebaseAuthProvider[]
            {
                new EmailProvider()
            }
        });

        private static readonly FirebaseClient firebase = new FirebaseClient(FirebaseUrl);

        // 🔹 LOGIN
        public static async Task<Usuario> LoginAsync(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
                return null;

            try
            {
                var auth = await authClient.SignInWithEmailAndPasswordAsync(email, senha);
                var userId = auth.User.Uid;

                var usuario = await firebase
                    .Child("Usuarios")
                    .Child(userId)
                    .OnceSingleAsync<Usuario>();

                if (usuario == null)
                {
                    usuario = new Usuario
                    {
                        Uid = userId,
                        Email = email
                    };
                }

                // 🔹 Salvar sessão local
                Preferences.Set("UserToken", usuario.Uid);
                Preferences.Set("UserEmail", usuario.Email);
                Preferences.Set("UserName", usuario.Name ?? "");
                Preferences.Set("UserRole", usuario.Role ?? "user");

                if (!string.IsNullOrEmpty(usuario.EmpresaId))
                    Preferences.Set("EmpresaId", usuario.EmpresaId);

                return usuario;
            }
            catch (FirebaseAuthException fex)
            {
                Console.WriteLine($"FirebaseAuthException: {fex.Reason} - {fex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro genérico: " + ex.Message);
                return null;
            }
        }

        // 🔹 REGISTRO
        public static async Task<Usuario> RegisterAsync(string email, string senha, string role, string nome, string empresaId = null)
        {
            try
            {
                var auth = await authClient.CreateUserWithEmailAndPasswordAsync(email, senha);
                var userId = auth.User.Uid;

                var novoUsuario = new Usuario
                {
                    Uid = userId,
                    Email = email,
                    Role = role,
                    Name = nome,
                    EmpresaId = empresaId
                };

                await firebase.Child("Usuarios").Child(userId).PutAsync(novoUsuario);

                // salvar preferências locais
                Preferences.Set("UserToken", userId);
                Preferences.Set("UserEmail", email);
                Preferences.Set("UserRole", role);
                Preferences.Set("UserName", nome);
                if (!string.IsNullOrWhiteSpace(empresaId))
                    Preferences.Set("EmpresaId", empresaId);

                return novoUsuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao registrar usuário: " + ex.Message);
                return null;
            }
        }

        // 🔹 OBTÉM USUÁRIO LOGADO
        public static async Task<Usuario> GetUsuarioLogadoAsync()
        {
            var userId = Preferences.Get("UserToken", null);
            if (string.IsNullOrEmpty(userId))
                return null;

            try
            {
                var usuario = await firebase
                    .Child("Usuarios")
                    .Child(userId)
                    .OnceSingleAsync<Usuario>();

                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao obter usuário logado: " + ex.Message);
                return null;
            }
        }

        // 🔹 LOGOUT
        public static void Logout()
        {
            Preferences.Remove("UserToken");
            Preferences.Remove("UserEmail");
            Preferences.Remove("UserRole");
            Preferences.Remove("UserName");
            Preferences.Remove("EmpresaId");
        }
    }
}
