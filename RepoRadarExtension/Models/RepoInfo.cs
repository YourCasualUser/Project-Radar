using System;
using System.Collections.Generic;
using System.Text;

namespace RepoRadarExtension.Models
{
    internal sealed record RepoInfo(string Name, string Path, string Branch, Ide Ides);
}
