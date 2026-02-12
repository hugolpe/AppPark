using AppPark.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppPark.Services;
public interface IVehicleRegistrationService
{
    Task<IEnumerable<Vehicle>> GetPlacasAsync();
}