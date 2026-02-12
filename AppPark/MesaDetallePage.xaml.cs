using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;

namespace AppPark
{
    public partial class MesaDetallePage : ContentPage
    {
        public ObservableCollection<ItemPedido> Productos { get; } = new();
        public ObservableCollection<ProductoCatalogo> Catalogo { get; } = new();

        private decimal _granTotal;
        public decimal GranTotal
        {
            get => _granTotal;
            set
            {
                if (_granTotal == value) return;
                _granTotal = value;
                OnPropertyChanged(nameof(GranTotal));
            }
        }

        private string mesaActual;

        public MesaDetallePage(string mesa)
        {
            InitializeComponent();
            BindingContext = this;

            mesaActual = mesa;
            lblMesa.Text = $"Mesa: {mesaActual}";

            // Cargar productos desde la API
            _ = CargarProductosDesdeApi();

            // Cargar cantidades
            pickerCantidad.ItemsSource = new List<string> { "1", "2", "3", "4", "5", "10" };

            RecalcularTotal();
        }

        private void RecalcularTotal()
        {
            GranTotal = Productos.Sum(p => p.Total);
        }

        private void OnAgregarProducto(object sender, EventArgs e)
        {
            if (pickerProducto.SelectedItem is not ProductoCatalogo prod)
            {
                DisplayAlert("Error", "Debe seleccionar un producto.", "OK");
                return;
            }

            if (pickerCantidad.SelectedItem == null)
            {
                DisplayAlert("Error", "Debe seleccionar una cantidad.", "OK");
                return;
            }

            if (!int.TryParse(pickerCantidad.SelectedItem.ToString(), out int cantidad))
            {
                DisplayAlert("Error", "Cantidad inválida.", "OK");
                return;
            }

            Productos.Add(new ItemPedido
            {
                Nombre = prod.ProductoNombre,
                Cantidad = cantidad,
                Precio = prod.ProductoPrecio
            });

            RecalcularTotal();

            pickerProducto.SelectedItem = null;
            pickerCantidad.SelectedItem = null;
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Guardado", $"Pedido para {mesaActual} guardado correctamente.", "OK");
            await Navigation.PopAsync();
        }

        private async void OnCancelarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async Task CargarProductosDesdeApi()
        {
            try
            {
                using var client = new HttpClient();

                string url = "https://subpar-overidly-meta.ngrok-free.dev/api/Productos/lista-productos";

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var lista = JsonConvert.DeserializeObject<List<ProductoCatalogo>>(json);

                Catalogo.Clear();
                foreach (var item in lista)
                    Catalogo.Add(item);

                // 🔥 Binding correcto
                pickerProducto.ItemsSource = Catalogo;
                pickerProducto.ItemDisplayBinding = new Binding("Display");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar los productos.\n{ex.Message}", "OK");
            }
        }
    }

    // ================================================================
    //  MODELOS — FUERA de MesaDetallePage  (CORRECCIÓN PRINCIPAL)
    // ================================================================

    public class ItemPedido : INotifyPropertyChanged
    {
        private string _nombre;
        private int _cantidad;
        private decimal _precio;

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (_nombre == value) return;
                _nombre = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(Total));
            }
        }

        public int Cantidad
        {
            get => _cantidad;
            set
            {
                if (_cantidad == value) return;
                _cantidad = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(Total));
            }
        }

        public decimal Precio
        {
            get => _precio;
            set
            {
                if (_precio == value) return;
                _precio = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(Total));
            }
        }

        public decimal Total => Cantidad * Precio;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class ProductoCatalogo
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; }
        public decimal ProductoPrecio { get; set; }

        public string Display => $"{ProductoNombre} - ${ProductoPrecio:N0}";
    }
}
