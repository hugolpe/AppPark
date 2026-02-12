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
    // Remove this duplicate class definition if another SunmiPrinterService exists in this namespace.
    // public class SunmiPrinterService
    // {
    //     ...
    // }
}