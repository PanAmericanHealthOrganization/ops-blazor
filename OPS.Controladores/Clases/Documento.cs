using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPS.Controladores.Clases
{
    public class Documento
    {
        public static Tamano ObtenerTamano()
        {
            // Tamaño estándar de una hoja tamaño carta en centímetros (horizontal)
            double anchoCm = 27.94; // 11 pulgadas
            double altoCm = 34.59; // 8.5 pulgadas

            // Resolución en píxeles por centímetro (PPCM)
            double ppcm = 120 / 2.54; // 96 PPI / 2.54 cm por pulgada

            // Calcular dimensiones en píxeles
            int anchoPixels = (int)(anchoCm * ppcm);
            int altoPixels = (int)(altoCm * ppcm);

            return new Tamano() { alto = altoPixels, ancho = anchoPixels };
        }
    }
}
