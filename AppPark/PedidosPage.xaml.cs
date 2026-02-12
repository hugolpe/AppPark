using System;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace AppPark
{
    public partial class PedidosPage : ContentPage
    {
        public ObservableCollection<string> Mesas { get; } = new();

        public PedidosPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void OnAreaChanged(object sender, EventArgs e)
        {
            var picker = sender as Picker ?? pickerArea;
            string area = picker?.SelectedItem?.ToString() ?? "";

            lblAreaSeleccionada.Text = string.IsNullOrEmpty(area)
                ? "No ha seleccionado un área"
                : $"Área seleccionada: {area}";

            // Limpia mesas
            Mesas.Clear();

            // Agrega las mesas según el área
            switch (area)
            {
                case "Salón Principal":
                    for (int i = 1; i <= 10; i++)
                        Mesas.Add($"Mesa {i}");
                    break;

                case "Terraza":
                    Mesas.Add("Mesa T1");
                    Mesas.Add("Mesa T2");
                    Mesas.Add("Mesa T3");
                    Mesas.Add("Mesa T4");
                    break;

                case "Otra Área":
                    Mesas.Add("Mesa A1");
                    Mesas.Add("Mesa A2");
                    Mesas.Add("Mesa A3");
                    break;
            }
        }

        // Called from XAML: SelectionChanged="OnMesaSeleccionada"
        async void OnMesaSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (e == null || e.CurrentSelection == null || e.CurrentSelection.Count == 0)
                    return;

                // Assuming the items are plain strings ("Mesa 1", etc.)
                var selectedMesa = e.CurrentSelection[0] as string;
                if (string.IsNullOrEmpty(selectedMesa))
                    return;

                // Deselect so the same item can be tapped again later
                if (sender is CollectionView cv)
                    cv.SelectedItem = null;

                // Navigate to the detail page.
                // Option A: If you have a constructor that accepts the mesa name:
                await Navigation.PushAsync(new MesaDetallePage(selectedMesa));

                // Option B (alternative using Shell routing with query):
                // await Shell.Current.GoToAsync($"mesadetalle?mesa={Uri.EscapeDataString(selectedMesa)}");
            }
            catch (Exception ex)
            {
                // Minimal error handling: you can replace with logging or user feedback.
                System.Diagnostics.Debug.WriteLine($"Navigation error: {ex}");
            }
        }
    }
}
