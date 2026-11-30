using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPS.Controladores.Clases
{
    internal sealed class PreserveAttribute : Attribute
    {
        public bool AllMembers { get; set; }

        public bool Conditional { get; set; }
    }
}
