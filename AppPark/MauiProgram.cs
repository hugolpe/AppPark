using Microsoft.Extensions.Logging;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using AppPark.Services;
using AppPark.Pages;
using CommunityToolkit.Maui; // Add this using if not present

namespace AppPark
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit() // Fix: Chain this directly after .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .UseBarcodeReader();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Register app services
            builder.Services.AddSingleton<IVehicleRegistrationService, VehicleRegistrationService>();

            return builder.Build();
        }
    }

    //public partial class AppShell : Shell
    //{
    //    public AppShell()
    //    {
    //        InitializeComponent();
    //        Routing.RegisterRoute("Placas", typeof(PlacasPage));
    //    }
    //}
}
