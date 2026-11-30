using Firebase.Database;
using Libreria.Clases;
using Microsoft.Maui;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Firebase
{
    public class Conexion
    {
        string path = @"ruta/a/clave_privada.json";
        FirebaseClient client = new FirebaseClient("https://ops-algoritmos-default-rtdb.firebaseio.com/");

        public async Task<List<Algoritmo>> CargarTodoAsync()
        {
            client = new FirebaseClient("https://ops-algoritmos-default-rtdb.firebaseio.com/");
            var result = await client.Child("").OnceAsync<object>();

            var algoritmosNode = client.Child("");
            var algoritmosSnapshot = await algoritmosNode.OnceAsync<object>();

            var listaAlgoritmos = new List<Algoritmo>();
            Algoritmo algoritmo = new Algoritmo();
            List<Id> idList = new List<Id>();

            foreach (var algoritmoTmp in algoritmosSnapshot)
            {
                var algoritmoJSON = algoritmoTmp.Object.ToString();
                Dictionary<string, Id> ids = JsonConvert.DeserializeObject<Dictionary<string, Id>>(algoritmoJSON);
                foreach (var kvp in ids)
                {
                    Id id = kvp.Value;
                    idList.Add(id);
                }
                algoritmo.Ids = idList;

                listaAlgoritmos.Add(algoritmo);
            }
            return listaAlgoritmos;
        }

        public async Task<string> CargarTodoJSONRaw()
        {
            client = new FirebaseClient("https://ops-algoritmos-default-rtdb.firebaseio.com/");
            var algoritmosNode = client.Child("");
            var algoritmosSnapshot = await algoritmosNode.OnceAsync<object>();

            string json = "";
            foreach (var algoritmoTmp in algoritmosSnapshot)
            {
                var algoritmoJSON = algoritmoTmp.Object.ToString();
                json = algoritmoJSON;
            }

        
            return json;
        }
    }
}
