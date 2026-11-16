using ProjectRadarExtension.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProjectRadarExtension.Services;

internal static class IdeDetector
{
    public static Ide Detect(string directory)
    {
        Ide ides = Ide.None;
        Search(directory, ides);
        return ides;
        /*
        try
        {
            bool hasVsCode =
            Directory.Exists(Path.Combine(folderPath, ".vscode")) ||
            Directory.GetFiles(folderPath, "*.code-workspace").Length > 0;

            bool hasVisualStudio =
                Directory.Exists(Path.Combine(folderPath, ".vs")) ||
                Directory.GetFiles(folderPath, "*.sln").Length > 0 ||
                Directory.GetFiles(folderPath, "*.slnx").Length > 0;

            if (hasVsCode) ides |= Ide.VsCode;
            if (hasVisualStudio) ides |= Ide.VisualStudio;
        }
        catch (UnauthorizedAccessException)
        {

        }
        catch (IOException)
        {

        }
        catch(Exception)
        {

        }

        return ides;
        */
    }

    private static void Search(string directory, int depth, int maxDepth, Ide ides)
    {
        try
        {

        }
        catch (Exception ex) when (ex is UnauthorizedAccessException
                                      or IOException)
        {

        }
    }
}
