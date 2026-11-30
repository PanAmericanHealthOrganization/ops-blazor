namespace OPS_Blazor;

public partial class App : Application
{
    public static Window window;
    public App()
	{
		InitializeComponent();

		MainPage = new MainPage();
    }


    protected override Window CreateWindow(IActivationState activationState)
    {
        window = base.CreateWindow(activationState);


        // Get display size
        var displayInfo = DeviceDisplay.Current.MainDisplayInfo;

        //// Center the window
        //window.X = (displayInfo.Width / displayInfo.Density - window.Width) / 2;
        //window.Y = (displayInfo.Height / displayInfo.Density - window.Height) / 2;

        //window.MinimumWidth = 700;
        //window.MaximumWidth = 700;
        //window.MinimumHeight = 500;
        //window.MaximumHeight = 500;

        //// Give the Window time to resize
        //Dispatcher.Dispatch(() =>
        //{
        //    window.MinimumWidth = 0;
        //    window.MinimumHeight = 0;
        //    window.MaximumWidth = 700;
        //    window.MaximumHeight = 700;
        //});

        //// Manipulate Window object

        return window;
    }
}
