using AppPark.Services;


namespace AppPark.Pages;

public partial class TicketPreviewPage
{
    readonly ISunmiPrinterService _printer;
    readonly string _placa;
    readonly int _ticket;
    readonly DateTime _fecha;

    public TicketPreviewPage()
    {
        InitializeComponent();

        _placa = "ABC123";
        _ticket = 123456; // ejemplo
        _fecha = DateTime.Now;

        _printer = DependencyService.Get<ISunmiPrinterService>();
        _printer?.Init();
    }

    private void OnImprimir(object sender, EventArgs e)
    {
        _printer?.PrintEntrada(_placa, _ticket, _fecha);
    }
}
