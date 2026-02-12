using AppPark.Models;
using AppPark.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace AppPark.ViewModels;
public class PlacasViewModel : BindableObject
{
    private readonly IVehicleRegistrationService _service;
    private bool _isBusy;

    public ObservableCollection<Vehicle> Placas { get; } = new();
    public ICommand RefreshCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }

    public PlacasViewModel(IVehicleRegistrationService service)
    {
        _service = service;
        RefreshCommand = new Command(async () => await LoadAsync());
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            Placas.Clear();
            var items = await _service.GetPlacasAsync();
            foreach (var v in items) Placas.Add(v);
        }
        finally
        {
            IsBusy = false;
        }
    }
}