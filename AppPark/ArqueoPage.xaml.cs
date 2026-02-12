using System.Collections.ObjectModel;

namespace AppPark;

public partial class ArqueoPage : ContentPage
{
    public ObservableCollection<ItemArqueo> Items { get; set; }

    public ArqueoPage()
    {
        InitializeComponent();
        Items = new ObservableCollection<ItemArqueo>
        {
            new ItemArqueo(100000),
            new ItemArqueo(50000),
            new ItemArqueo(20000),
            new ItemArqueo(10000),
            new ItemArqueo(5000),
            new ItemArqueo(2000),
            new ItemArqueo(1000),
            new ItemArqueo(500),
            new ItemArqueo(200),
            new ItemArqueo(100),
            new ItemArqueo(50)
        };

        BindingContext = this;
        CalcularTotalGeneral();
    }

    // Cuando cambian las cantidades
    private void OnCantidadChanged(object sender, TextChangedEventArgs e)
    {
        CalcularTotalGeneral();
    }

    // Limpiar todas las cantidades
    private void OnLimpiarClicked(object sender, EventArgs e)
    {
        foreach (var item in Items)
        {
            item.Cantidad = 0;
        }

        ListaArqueo.ItemsSource = null;
        ListaArqueo.ItemsSource = Items;

        CalcularTotalGeneral();
    }

    // Cerrar caja (sumatoria final)
    private async void OnCerrarCajaClicked(object sender, EventArgs e)
    {
        long total = Items.Sum(x => x.Total);
        await DisplayAlert("Cierre de Caja", $"Total contado: ${total:N0}", "OK");
    }

    // Recalcula el total general
    private void CalcularTotalGeneral()
    {
        long total = Items.Sum(x => x.Total);
        lblGranTotal.Text = $"Total: ${total:N0}";
    }
}

public class ItemArqueo : BindableObject
{
    public int Valor { get; set; }

    private int _cantidad;
    public int Cantidad
    {
        get => _cantidad;
        set
        {
            _cantidad = value;
            OnPropertyChanged(nameof(Cantidad));
            OnPropertyChanged(nameof(Total));
        }
    }

    public long Total => Valor * Cantidad;

    public ItemArqueo(int valor)
    {
        Valor = valor;
        Cantidad = 0;
    }
}
