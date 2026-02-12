using AppPark.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppPark.Services;
public class VehicleRegistrationService : IVehicleRegistrationService
{
    // Replace this mock with an HTTP call to your backend when ready.
    public Task<IEnumerable<Vehicle>> GetPlacasAsync()
    {
        var now = DateTime.Now;
        var list = new List<Vehicle>
        {
            new() { Placa = "ABC-123", Ticket = 1001, FechaEntrada = now.AddMinutes(-30) },
            new() { Placa = "XYZ-987", Ticket = 1002, FechaEntrada = now.AddMinutes(-20) },
            new() { Placa = "MNO-456", Ticket = 1003, FechaEntrada = now.AddMinutes(-5) }
        };
        return Task.FromResult<IEnumerable<Vehicle>>(list);
    }
}