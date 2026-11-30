using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Modelo
{
    public class ModeloGlobal
    {
        private static ModeloGlobal instance;
        private static readonly object lockObject = new object();

        // Constructor privado para evitar que se instancie directamente desde fuera de la clase
        private ModeloGlobal()
        {
            // Inicialización de la instancia
        }

        // Propiedad estática para acceder a la instancia del Singleton
        public static ModeloGlobal Instance
        {
            get
            {
                // Verificar si la instancia ya ha sido creada
                if (instance == null)
                {
                    // Utilizar un bloqueo para asegurar que solo se crea una instancia en un entorno multi-hilo
                    lock (lockObject)
                    {
                        // Verificar nuevamente si la instancia sigue siendo nula
                        if (instance == null)
                        {
                            // Crear la instancia
                            instance = new ModeloGlobal();
                        }
                    }
                }

                return instance;
            }
        }

        // Métodos y propiedades de la clase SingletonExample

        public string IdiomaActual()
        {
            // Obtener el idioma nativo del teléfono
            CultureInfo nativeCulture = CultureInfo.CurrentCulture;
            string nativeLanguage = nativeCulture.Name;
            return nativeLanguage;
        }

    }
}
