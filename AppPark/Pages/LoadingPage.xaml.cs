using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;

namespace AppPark.Pages
{
    public partial class LoadingPage : ContentPage
    {
        CancellationTokenSource? _cts;

        public LoadingPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _cts = new CancellationTokenSource();
            _ = StartAnimationAsync(_cts.Token);
            _ = LoadAppAsync(_cts.Token);
        }

        protected override void OnDisappearing()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            base.OnDisappearing();
        }

        private async Task StartAnimationAsync(CancellationToken ct)
        {
            if (Logo is null) return;

            try
            {
                while (!ct.IsCancellationRequested)
                {
                    await Logo.RotateTo(360, 1200, Easing.Linear);
                    if (ct.IsCancellationRequested) break;
                    Logo.Rotation = 0;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Animation error: {ex}");
            }
        }

        private async Task LoadAppAsync(CancellationToken ct)
        {
            try
            {
                await Task.Delay(2500, ct);
            }
            catch (OperationCanceledException) { return; }

            if (ct.IsCancellationRequested) return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    Application.Current.MainPage = new AppShell();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to set MainPage: {ex}");
                }
            });
        }
    }
}
