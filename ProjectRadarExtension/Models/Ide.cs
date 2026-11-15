using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectRadarExtension.Models
{
    [Flags]
    internal enum Ide
    {
        None = 0,
        VsCode = 1,
        VisualStudio = 2,
        Both = VsCode | VisualStudio
    }
}
