using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using Servico;

namespace PARIK.Views;

public partial class HeaderContentView : ContentView
{
    private static readonly string FirebaseUrl = "https://parik-9c2a3-default-rtdb.firebaseio.com/";
    private static readonly string FirebaseApiKey = "AIzaSyDg8q1wN6zSVtHAbh5aQW6t-FE3PWDOnvc";
    private FirebaseAuthClient authClient;
    private FirebaseClient firebaseClient;

    public HeaderContentView()
    {
        InitializeComponent();
        InitializeFirebase();
        LoadUserInfoAsync();
    }

    private void InitializeFirebase()
    {
        var config = new FirebaseAuthConfig
        {
            ApiKey = FirebaseApiKey,
            AuthDomain = "parik-9c2a3.firebaseapp.com",
            Providers = new FirebaseAuthProvider[]
            {
                    new EmailProvider()
            }
        };
        authClient = new FirebaseAuthClient(config);
        firebaseClient = new FirebaseClient(FirebaseUrl);
    }

    private async void LoadUserInfoAsync()
    {
        try
        {
            var user = authClient.User;

            if (user != null)
            {
                // Busca o nó do usuário pelo UID
                var usuario = await firebaseClient
                    .Child("Usuarios")
                    .Child(user.Uid)
                    .OnceSingleAsync<Usuario>();

                if (usuario != null)
                {
                    LabelNome.Text = usuario.Name?.ToUpper() ?? "USUÁRIO";
                    LabelEmail.Text = usuario.Email ?? "";

                    // Se tiver imagem
                    if (!string.IsNullOrEmpty(usuario.ImagemFunc))
                        ProfileImage.Source = ImageSource.FromUri(new Uri(usuario.ImagemFunc));
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar dados do usuário: {ex.Message}");
        }
    }
}