
using Microsoft.Extensions.FileProviders;
using Microsoft.Maui;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System.Resources;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using System.Text;
using Microsoft.JSInterop;
using Acr.UserDialogs;
using System;
using Microsoft.Maui.Devices;
using Libreria.Clases;
using Libreria.Interfaces;
using Libreria.Modelo;

namespace OPS_Blazor;

public partial class MainPage : ContentPage
{

    //private IServiceProvider serviceProvider;
    //serviceProvider = MauiApplication.Current.Services;
    //List<string> filesAndFolders = ListFilesAndFolders2(serviceProvider);

    //string databaseUrl = "https://rendszer.co/dist/ops.sqlite";
    string databaseUrl = "https://ops.tactomotion.com/api/AlgoritmoOffline";

    private readonly IIdioma _idioma;

    public MainPage()
    {
        InitializeComponent();
        DownloadFileAsync();

        //_idioma = DependencyService.Get<IIdioma>();
        //_idioma = (IIdioma)App.Current.Resources["IIdioma"];
        string idioma = ModeloGlobal.Instance.IdiomaActual();

        this.Appearing += OnPageAppearing;

    }

    void OnPageAppearing(object sender, EventArgs e)
    {
        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            var tarea1 = new Thread(temporal =>
            {
                Thread.Sleep(1000);
                Redimensionar();
            });

            tarea1.Name = "Hilo_EnvioDoc3erosPrevisora";
            tarea1.IsBackground = true;
            tarea1.SetApartmentState(ApartmentState.STA);
            tarea1.Start();
        }

        if (DeviceInfo.Current.Platform.Equals(DevicePlatform.MacCatalyst))
        {
            Redimensionar();
        }
    }

    private async void DownloadFileAsync()
    {
        try
        {
            if (EstaConectadoInternet())
            {
                if (DeviceInfo.Current.Platform.Equals(DevicePlatform.Android) ||
               DeviceInfo.Current.Platform.Equals(DevicePlatform.WinUI) ||
               DeviceInfo.Current.Platform.Equals(DevicePlatform.MacCatalyst)
               )
                {

                    var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "");
                    string databaseFilePath = Path.Combine(path, "ops.json");
                    if (File.Exists(databaseFilePath))
                    {
                        File.Delete(databaseFilePath);
                    }
                    using (HttpClient client = new HttpClient())
                    {
                        byte[] fileBytes = await client.GetByteArrayAsync(databaseUrl);
                        File.WriteAllBytes(databaseFilePath, fileBytes);
                    }
                }
                else
                {
                    if (DeviceInfo.Current.Platform.Equals(DevicePlatform.iOS))
                    {
                        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "");
                        string databaseFilePath = Path.Combine(path, "ops.json");
                        if (File.Exists(databaseFilePath))
                        {
                            File.Delete(databaseFilePath);
                        }
                        using (HttpClient client = new HttpClient())
                        {
                            byte[] fileBytes = await client.GetByteArrayAsync(databaseUrl);
                            File.WriteAllBytes(databaseFilePath, fileBytes);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            //await UserDialogs.Instance.AlertAsync(ex.Message, "Mensaje", "Aceptar");
        }

    }

    public void Redimensionar()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var window = App.window;
            var screenHeight = DeviceDisplay.MainDisplayInfo.Height;
            var screenWidth = DeviceDisplay.MainDisplayInfo.Width;

            // Calcula el tamaño deseado basado en el 80% de la altura de la pantalla
            var desiredHeight = screenHeight * 0.85;
            var desiredWidth = screenWidth * 0.25;
            var desiredSize = new Size(double.PositiveInfinity, desiredHeight);

            // Ajusta el tamaño de la ventana
            window.Width = desiredWidth;
            window.Height = desiredHeight;

            window.MinimumWidth = desiredWidth;
            window.MinimumHeight = desiredHeight;

            window.MaximumWidth = desiredWidth;
            window.MaximumHeight = desiredHeight;

            // Center the window
            window.X = (DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density - window.Width) / 2;
            window.Y = (DeviceDisplay.MainDisplayInfo.Height / DeviceDisplay.MainDisplayInfo.Density - window.Height) / 2;

            Console.WriteLine($"Screen Height: {screenHeight}, Screen Width: {screenWidth}");
        });


    }

    public bool EstaConectadoInternet()
    {
        var current = Connectivity.NetworkAccess;

        if (current == NetworkAccess.Internet)
        {
            // Está conectado a Internet
            return true;
        }
        else
        {
            // No está conectado a Internet
            return false;
        }
    }

}



//string internalStoragePath = FileSystem.Current.AppDataDirectory;
//List<string> ok = ListFilesAndFolders(Environment.GetFolderPath(Environment.SpecialFolder.Personal));
//List<string> ok = ListFilesAndFolders("/data/user/0/co.tactoapps.opsweb/");
//Directory.SetCurrentDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot"));
////string folderPath = System.AppContext.BaseDirectory + "/wwwroot/dist/";
//string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/wwwroot/dist/";
//string filePath = Path.Combine(folderPath, "database1.sqlite");

//using (var httpClient = new HttpClient())
//{
//    var fileBytes = await httpClient.GetByteArrayAsync(databaseUrl);
//    Directory.CreateDirectory(Path.GetDirectoryName(filePath));
//    File.WriteAllBytes(filePath, fileBytes);
//}
