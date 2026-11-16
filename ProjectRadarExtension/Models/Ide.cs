using System;

namespace ProjectRadarExtension.Models;

[Flags]
internal enum Ide
{
    None = 0,
    VsCode = 1,
    VisualStudio = 2,
    JetBrains = 4,
    Cursor = 8,
    Godot = 16,
}
