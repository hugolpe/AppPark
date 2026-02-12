namespace AppPark;

public partial class App : Application
{
    // Expose the built IServiceProvider so pages can resolve services if needed.
    public IServiceProvider ServicesProvider { get; }

    public App(IServiceProvider services)
    {
        InitializeComponent();
        ServicesProvider = services;
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        var window = base.CreateWindow(activationState);
        // Set the root page directly on the window, not via MainPage
        window.Page = new AppShell();
        return window;
    }
}
