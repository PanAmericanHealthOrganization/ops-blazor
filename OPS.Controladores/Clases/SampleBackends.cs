using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPS.Controladores.Clases
{
    [Flags]
    public enum SampleBackends
    {
        Memory = 1 << 0,
        OpenGL = 1 << 1,
        // Vulkan = 1 << 2,
        // Metal  = 1 << 3,
        // Dawn   = 1 << 4,

        All = Memory | OpenGL // | Vulkan | Metal | Dawn,
    }
}
