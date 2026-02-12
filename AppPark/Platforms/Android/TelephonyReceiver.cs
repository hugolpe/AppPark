using Android.App;
using Android.Content;
using Android.Telephony;
using AppPark.Popups;
using CommunityToolkit.Maui.Views;
// Remove or correct the following using directive if 'AppPark.Views.Popups' does not exist or is incorrectly named
// using AppPark.Views.Popups;

// If the correct namespace for BlockedCallPopup is different, update the using directive accordingly.
// For example, if BlockedCallPopup is in AppPark.Popups, use:
// using AppPark.Popups;

// If BlockedCallPopup is defined elsewhere, provide the correct namespace here.

// Add alias for Microsoft.Maui.Controls.Application to resolve ambiguity
using MauiApp = Microsoft.Maui.Controls.Application;

namespace AppPark.Platforms.Android
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    [IntentFilter(new[] { TelephonyManager.ActionPhoneStateChanged })]
    public class TelephonyReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            string state = intent.GetStringExtra(TelephonyManager.ExtraState);

            if (state == TelephonyManager.ExtraStateRinging)
            {
                string incomingNumber = intent.GetStringExtra(TelephonyManager.ExtraIncomingNumber);

                if (incomingNumber == null) return;

                incomingNumber = System.Text.RegularExpressions.Regex
                    .Replace(incomingNumber, @"\D", "");

                // Si NO es permitido → mostrar alerta
                if (!EsNumeroPermitido(incomingNumber))
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        var popup = new BlockedCallPopup(incomingNumber);
                        MauiApp.Current.MainPage.ShowPopup(popup);
                    });
                }
            }
        }

        bool EsNumeroPermitido(string numero)
        {
            // Permitidos: Solo números colombianos
            return System.Text.RegularExpressions.Regex.IsMatch(
                numero,
                @"^(3\d{9}|(60[1-8])?\d{7})$"
            );
        }
    }
}
