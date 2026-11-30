using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPS.Controladores.Clases
{
    public class EditorSVG
    {
        public string idioma { get; set; }
        public string id { get; set; }
        public string contenido { get; set; }

        public Tipo tipo { get; set; }  
    }

    public enum Tipo
    {
        Tipo = 0,
        CajaTexto = 1,
        CajaTextoCorta = 2
    }
}
