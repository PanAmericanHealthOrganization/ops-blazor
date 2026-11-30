using Firebase.Database;
using Firebase.Database.Query;
using Libreria.Clases;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Pruebas_Unitarias

{
    public class Tests
    {

        string path = @"ruta/a/clave_privada.json";
        FirebaseClient client = new FirebaseClient("https://ops-algoritmos-default-rtdb.firebaseio.com/");

        [SetUp]
        public void Setup()
        {
            client = new FirebaseClient("https://ops-algoritmos-default-rtdb.firebaseio.com/");
        }

        [Test]
        public async Task Test1Async()
        {
            var result = await client.Child("").OnceAsync<object>();
            //foreach (var item in result)
            //{
            //    Debug.WriteLine(item.Key + ": " + item.Object);
            //}


            var usersNode = client.Child("");
            var usersSnapshot = await usersNode.OnceAsync<object>();

            var users = new List<Algoritmo>();

            foreach (var userSnapshot in usersSnapshot)
            {
                var userJson = userSnapshot.Object.ToString();
                var user = JsonConvert.DeserializeObject<Algoritmo>(userJson);
                users.Add(user);
            }


            try
            {
                var firebaseObject = await client.Child("").OnceAsync<object>();
                string json = JsonConvert.SerializeObject(firebaseObject);
                List<Algoritmo> usuarios = JsonConvert.DeserializeObject<List<Algoritmo>>(json);

                var miObjeto = new { Nombre = "Ejemplo", Valor = 123 };
                var resultado = await client.Child("miObjeto").PostAsync(miObjeto);
                Console.WriteLine(resultado.Key);

            }
            catch (Exception ex)
            {
            }


            Assert.Pass();
        }
    }
}