using System;
using Microsoft.Maui.Controls;

namespace AppPark.Pages
{
    public partial class PlacasPage : ContentPage
    {
        public PlacasPage()
        {
            InitializeComponent();
        }

        // Remove this method if you deleted the XAML button
        private async void OnScanClicked(object sender, EventArgs e)
        {
            if (Shell.Current != null)
                await Shell.Current.GoToAsync("//scanner");
            else
                await DisplayAlert("Error", "Navegación Shell no inicializada.", "OK");
        }
    }
}