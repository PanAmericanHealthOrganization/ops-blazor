using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPS.Controladores.Clases
{
    [Flags]
    public enum SamplePlatforms
    {
        iOS = 1 << 0,
        Android = 1 << 1,
        OSX = 1 << 2,
        WindowsDesktop = 1 << 3,
        UWP = 1 << 4,
        tvOS = 1 << 5,

        All = iOS | Android | OSX | WindowsDesktop | UWP | tvOS,

        AllWindows = WindowsDesktop | UWP,
        AllAndroid = Android,
        AlliOS = iOS | tvOS,
        AllApple = iOS | tvOS | OSX,
        AllMobile = iOS | tvOS | Android | UWP,
        AllDesktop = WindowsDesktop | OSX,
    }
}
