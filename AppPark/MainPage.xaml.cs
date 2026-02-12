using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Microsoft.Maui.Controls;

namespace AppPark;

public partial class MainPage : ContentPage
{
    private readonly HttpClient _httpClient = new HttpClient();

    public MainPage()
    {
        InitializeComponent();
    }




    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var email = txtEmail.Text?.Trim();
        var password = txtPassword.Text?.Trim();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            lblResultado.Text = "⚠️ Ingrese email y contraseña";
            return;
        }

        var url = "https://subpar-overidly-meta.ngrok-free.dev/api/accounts/login";

        var data = new
        {
            email = email,
            password = password
        };

        var json = JsonConvert.SerializeObject(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                lblResultado.Text = "✅ Login correcto";

                if (Shell.Current == null)
                {
                    await DisplayAlert("ERROR", "Shell.Current ES NULL 😡", "OK");
                    return;
                }

                // Enable the flyout (side menu) and open it after successful login
                Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
                Shell.Current.FlyoutIsPresented = true;

                //// ✅ Aquí puedes navegar a la nueva pantalla
                //await Navigation.PushAsync(new PlacasPage());

                // ✅ ahora (no permite volver atrás)
                //Application.Current.MainPage = new NavigationPage(new PlacasPage());
                await Shell.Current.GoToAsync("//Placas");

            }
            else
            {
                lblResultado.Text = $"❌ Credenciales incorrectas ({response.StatusCode})";
            }
        }
        catch (Exception ex)
        {
            lblResultado.Text = $"⚠️ Error: {ex.Message}";
        }
    }
}
