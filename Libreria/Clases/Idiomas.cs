using Libreria.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Clases
{
    public class Idiomas : IIdioma
    {
        public string IdiomaActual()
        {
            // Obtener el idioma nativo del teléfono
            CultureInfo nativeCulture = CultureInfo.CurrentCulture;
            string nativeLanguage = nativeCulture.Name;
            return nativeLanguage;
        }
    }
}
