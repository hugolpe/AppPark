using ZXing.Net.Maui;

namespace AppPark;

public partial class ScannerPage : ContentPage
{
    public ScannerPage()
    {
        InitializeComponent();

        //camara.Options = new BarcodeReaderOptions
        //{
        //    Formats = Enum.GetValues<BarcodeFormat>()
        //        .Aggregate((a, b) => a | b),
        //    AutoRotate = true,
        //    TryHarder = true,
        //    Multiple = false
        //};

        camara.Options = new BarcodeReaderOptions
        {
            Formats =
        BarcodeFormat.QrCode |
        BarcodeFormat.Code128 |
        BarcodeFormat.Code39 |
        BarcodeFormat.Code93 |
        BarcodeFormat.Codabar |
        BarcodeFormat.Ean8 |
        BarcodeFormat.Ean13 |
        //BarcodeFormat.Upca |
        //BarcodeFormat.Upce |
        BarcodeFormat.Itf,
            AutoRotate = true,
            TryHarder = true,
            Multiple = false
        };


        camara.IsDetecting = true;
    }
    private void camara_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        var result = e.Results?.FirstOrDefault();
        if (result == null) return;

        // ✅ obtener el texto real del código
        var code = result.Value;
        if (string.IsNullOrWhiteSpace(code)) return;

        Dispatcher.Dispatch(() =>
        {
            lblCodigo.Text = $"✅ Código leído: {code}";
            camara.IsDetecting = false;
        });
    }


    private void ReiniciarLectura(object sender, EventArgs e)
    {
        lblCodigo.Text = "📷 Escaneando...";
        camara.IsDetecting = true;
    }


}



//using ZXing.Net.Maui;

//namespace AppPark;

//public partial class ScannerPage : ContentPage
//{
//    public ScannerPage()
//    {
//        InitializeComponent();

//        //camara.Options = new BarcodeReaderOptions
//        //{
//        //    Formats = (BarcodeFormat)Enum.GetValues(typeof(BarcodeFormat)).Cast<int>().Aggregate((a, b) => a | b), // ✅ detecta TODOS
//        //    AutoRotate = true,
//        //    TryHarder = true,
//        //    Multiple = false
//        //};

//        camara.Options = new BarcodeReaderOptions
//        {
//            Formats = Enum.GetValues<BarcodeFormat>()
//                  .Aggregate((a, b) => a | b),
//            AutoRotate = true,
//            TryHarder = true,
//            Multiple = false
//        };


//        camara.IsDetecting = true; // ✅ activar detección
//    }

//    private void camara_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
//    {
//        var code = e.Results?.FirstOrDefault()?.Value;
//        if (string.IsNullOrWhiteSpace(code)) return;

//        Dispatcher.Dispatch(() =>
//        {
//            lblCodigo.Text = $"✅ Código leído: {code}";
//            camara.IsDetecting = false; // ✅ evitar múltiples lecturas
//        });
//    }
//}
