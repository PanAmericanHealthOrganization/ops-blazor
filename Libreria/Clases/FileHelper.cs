using Microsoft.Maui.Controls.PlatformConfiguration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Clases
{
    public class FileHelper
    {
        public static string ReadFileFromDocuments(string fileName)
        {
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(documentsPath, fileName);

            return ReadFile(filePath);
        }


        public static byte[] ReadFileAsBytes(string filePath)
        {
            if (DeviceInfo.Current.Platform.Equals(DevicePlatform.Android) ||
               DeviceInfo.Current.Platform.Equals(DevicePlatform.WinUI) ||
               DeviceInfo.Current.Platform.Equals(DevicePlatform.MacCatalyst))
            {
                string fullPath = Path.Combine(AppContext.BaseDirectory, filePath);
                if (File.Exists(fullPath))
                {
                    return File.ReadAllBytes(fullPath);
                }
            }
            else
            {
                if (DeviceInfo.Current.Platform.Equals(DevicePlatform.iOS))
                {
                    string fullPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), filePath);

                    if (File.Exists(fullPath))
                    {
                        return File.ReadAllBytes(fullPath);
                    }

                }
            }

            return null;
        }

        public static List<Algoritmo> LeerArchivoJson(byte[] bytes)
        {
            try
            {
                string contenido = Encoding.UTF8.GetString(bytes);
                var algoritmos = new List<Algoritmo>();

                Algoritmo algoritmo = new Algoritmo();
                List<Id> idList = new List<Id>();

                Dictionary<string, Id> ids = JsonConvert.DeserializeObject<Dictionary<string, Id>>(contenido);
                foreach (var kvp in ids)
                {
                    Id id = kvp.Value;
                    idList.Add(id);
                }
                algoritmo.Ids = idList;

                algoritmos.Add(algoritmo);
                return algoritmos;
            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que pueda ocurrir
                Console.WriteLine("Error al leer el archivo JSON: " + ex.Message);
                return null;
            }
        }

        public static List<Idioma> LeerArchivoIdiomaJson(byte[] bytes)
        {
            try
            {
                string contenido = Encoding.UTF8.GetString(bytes);
                var algoritmos = new List<Idioma>();
                Idioma algoritmo = new Idioma();
                List<Id> idList = new List<Id>();
                Idioma ids = JsonConvert.DeserializeObject<Idioma>(contenido);
                algoritmos.Add(ids);
                return algoritmos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer el archivo JSON: " + ex.Message);
                return null;
            }
        }

        //public static string ReadFileFromDownloads(string fileName)
        //{
        //    string downloadsPath = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads).AbsolutePath;
        //    string filePath = Path.Combine(downloadsPath, fileName);

        //    return ReadFile(filePath);
        //}

        private static string ReadFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                return File.ReadAllText(filePath);
            }
            else
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
        }

        public static bool GuardarIdioma(string idioma)
        {
            if (DeviceInfo.Current.Platform.Equals(DevicePlatform.Android) ||
            DeviceInfo.Current.Platform.Equals(DevicePlatform.WinUI) ||
            DeviceInfo.Current.Platform.Equals(DevicePlatform.MacCatalyst)
            )
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "");
                string databaseFilePath = Path.Combine(path, "idioma.json");
                if (File.Exists(databaseFilePath))
                {
                    File.Delete(databaseFilePath);
                }

                try
                {
                    Idioma idiomas = new Idioma() { nombre = idioma };
                    string contenido = JsonConvert.SerializeObject(idiomas);
                    byte[] bytes = Encoding.UTF8.GetBytes(contenido);
                    File.WriteAllBytes(databaseFilePath, bytes);
                    Console.WriteLine("Archivo JSON guardado correctamente.");
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al guardar el archivo JSON: " + ex.Message);
                }
            }
            else
            {
                if (DeviceInfo.Current.Platform.Equals(DevicePlatform.iOS))
                {
                    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "");
                    string databaseFilePath = Path.Combine(path, "idioma.json");
                    if (File.Exists(databaseFilePath))
                    {
                        File.Delete(databaseFilePath);
                    }

                    try
                    {
                        Idioma idiomas = new Idioma() { nombre = idioma };
                        string contenido = JsonConvert.SerializeObject(idiomas);
                        byte[] bytes = Encoding.UTF8.GetBytes(contenido);
                        File.WriteAllBytes(databaseFilePath, bytes);
                        Console.WriteLine("Archivo JSON guardado correctamente.");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error al guardar el archivo JSON: " + ex.Message);
                    }

                }
            }
            return false;
        }
    }
}
