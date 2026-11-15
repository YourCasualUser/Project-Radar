using System;

namespace ProjectRadarExtension.Models;

[Flags]
internal enum Ide
{
    None = 0,
    VsCode = 1,
    VisualStudio = 2,
    JetBrains = 3,
    Cursor = 4,
    Godot = 5,
}
