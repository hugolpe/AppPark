using System;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Microsoft.Maui.Controls;
using AppPark.Services;


[assembly: Dependency(typeof(AppPark.Platforms.Android.SunmiPrinterService))]
namespace AppPark.Platforms.Android
{
    // Restored to the simple printer service (no notifications/toasts/extra methods).
    public class SunmiPrinterService : Java.Lang.Object, ISunmiPrinterService, IServiceConnection
    {
        private IBinder _sunmiBinder;
        private bool _isConnected;

        public void Init()
        {
            try
            {
                var context = global::Android.App.Application.Context;
                var intent = new Intent();
                intent.SetPackage("woyou.aidlservice.jiuiv5");
                intent.SetAction("woyou.aidlservice.jiuiv5.IWoyouService");
                context.BindService(intent, this, Bind.AutoCreate);
                Log.Info("SUNMI", "Intentando conectar impresora...");
            }
            catch (Exception ex)
            {
                Log.Error("SUNMI", "Error iniciando servicio: " + ex);
            }
        }

        public void OnServiceConnected(ComponentName name, IBinder service)
        {
            _sunmiBinder = service;
            _isConnected = true;
            Log.Info("SUNMI", "✅ Servicio impresora conectado");
        }

        public void OnServiceDisconnected(ComponentName name)
        {
            _isConnected = false;
            _sunmiBinder = null;
            Log.Warn("SUNMI", "❌ Servicio impresora desconectado");
        }

        public void PrintEntrada(string placa, int ticket, DateTime fechaEntrada)
        {
            if (!_isConnected || _sunmiBinder == null)
            {
                Log.Warn("SUNMI", "❌ No conectado a servicio Sunmi");
                return;
            }

            try
            {
                var obj = Java.Lang.Object.GetObject<Java.Lang.Object>(_sunmiBinder.Handle, JniHandleOwnership.DoNotTransfer);
                var cls = obj.Class;

                string texto =
                    "**** PARQUEADERO ****\n" +
                    $"Ticket: {ticket}\n" +
                    $"Placa: {placa}\n" +
                    $"Entrada: {fechaEntrada:dd/MM/yyyy HH:mm:ss}\n" +
                    "----------------------\n\n";

                var mPrint = cls.GetMethod(
                    "printText",
                    Java.Lang.Class.FromType(typeof(Java.Lang.String)),
                    Java.Lang.Class.FromType(typeof(Java.Lang.Object))
                );
                mPrint.Invoke(obj, new Java.Lang.String(texto), null);

                var mWrap = cls.GetMethod(
                    "lineWrap",
                    Java.Lang.Integer.Type,
                    Java.Lang.Class.FromType(typeof(Java.Lang.Object))
                );
                // Use int instead of Java.Lang.Integer to avoid the obsolete warning
                mWrap.Invoke(obj, 3, null);

                Log.Info("SUNMI", "✅ Ticket impreso");
            }
            catch (Exception ex)
            {
                Log.Error("SUNMI", ex.ToString());
            }
        }
    }
}
