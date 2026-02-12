using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace AppPark.Services
{
    public interface IVehicleRegistrationService
    {
        Task<bool> ValidateAndRegisterAsync(string placa);
    }

    public class VehicleRegistrationService : IVehicleRegistrationService
    {
        private readonly ISunmiPrinterService _printer;

        public VehicleRegistrationService()
        {
            _printer = DependencyService.Get<ISunmiPrinterService>();
        }

        public async Task<bool> ValidateAndRegisterAsync(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa)) return false;

            // TODO: replace with real validation / backend call
            var valid = true;
            if (!valid) return false;

            var ticket = new Random().Next(1000, 9999);
            var fecha = DateTime.Now;

            // notify device and attempt print (printer handles disconnected state)
            _printer?.NotifyRegistroValido(placa, ticket, fecha);

            // optionally persist registration (async)
            await Task.CompletedTask;
            return true;
        }
    }
}