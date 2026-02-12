using Microsoft.Maui.Controls;
using AppPark.Pages;

namespace AppPark
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Keep route registration in the single AppShell class (avoid duplicate definitions)
            Routing.RegisterRoute("Placas", typeof(PlacasPage));
        }
    }
}


