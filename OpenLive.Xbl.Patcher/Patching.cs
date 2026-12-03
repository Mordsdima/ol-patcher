using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace OpenLive.Xbl.Patcher;

public class Patching
{
    private const string TargetDirRegistry = @"SOFTWARE\Microsoft\IdentityCRL";
    
    private static void ApplySinglePatch(string src, string target)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        using var resourceStream =
            assembly.GetManifestResourceStream($"OpenLive.Xbl.Patcher.Resources.{src}");
        if (resourceStream == null)
            throw new FileNotFoundException($"Could not find resource: {src}");

        using var fileStream = new FileStream(target, FileMode.Create, FileAccess.Write);
        resourceStream.CopyTo(fileStream);
    }

    private static string GetTargetDirValue()
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
        using var targetDirKey = baseKey.OpenSubKey(TargetDirRegistry);
        return targetDirKey!.GetValue("TargetDir")?.ToString();
    }
    
    public static void ApplyPatch(string titlePath)
    {
        // bro gosh this is mess
        var idcrlLibraryPath = titlePath != string.Empty ? titlePath : GetTargetDirValue();
        
        if (titlePath != string.Empty)
        {
            TitleManager.Title title;
            if ((title = TitleManager.ParseConfigurationFromFolder(titlePath)) == null)
            {
                MessageBox.Show("No title selected.");
                throw new InvalidOperationException();
            }
        
            if (title.IsPatched())
            {
                MessageBox.Show("The title is already patched.");
                throw new InvalidOperationException();
            }
        
            // now let's apply patches
            // no asi loader? okay..
            if (!Directory.EnumerateFiles(title.Path, "*.dll").Any(x => TitleManager.AsiLoaderNameDatabase.Contains(x)))
            {
                var executableName = Directory.EnumerateFiles(title.Path, "*.cfg").First().Replace(".cfg", "");
                var bestAsiLoaderName = GetLoaderName(PeImportReader.GetImportedDlls(executableName),
                    TitleManager.AsiLoaderNameDatabase);
                if (bestAsiLoaderName == null)
                {
                    // bro tried to break shit?
                    MessageBox.Show(
                        "It seems that this title is not officially supported by us. Installation canceled.",
                        "This title is not officially supported.",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    throw new OperationCanceledException();
                }
                
                if (!File.Exists(Path.Combine(titlePath, bestAsiLoaderName)))
                    ApplySinglePatch("asi_loader.dll", Path.Combine(titlePath, bestAsiLoaderName));
                else
                    // the crappiest check ever if you ask me
                    MessageBox.Show(
                        "There was a conflict, please report this, patch may not work properly.",
                        "Conflict",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
            // redirector (unconditional)
            ApplySinglePatch("redirector.asi", Path.Combine(titlePath, "redirector.asi"));
            // msidcrl40 (unconditional)
            ApplySinglePatch("msidcrl40.dll", Path.Combine(idcrlLibraryPath, "msidcrl40.dll"));
        }
        else
        {
            var sysPath = Environment.GetFolderPath(Environment.SpecialFolder.SystemX86);
            if (File.Exists(Path.Combine(sysPath, "xlive.dll")))
                File.Move(Path.Combine(sysPath, "xlive.dll"), Path.Combine(sysPath, "xlive.dll.bak"));
            
            ApplySinglePatch("xlive.dll", Path.Combine(sysPath, "xlive.dll"));
            
            // msidcrl40 (unconditional)
            ApplySinglePatch("msidcrl40.dll", Path.Combine(idcrlLibraryPath, "msidcrl4x.dll"));
        }
        
        // msidcrl67 (yoo 67)
        if (!Directory.Exists(Path.Combine(idcrlLibraryPath, "msidcrl67.dll")))
            ApplySinglePatch("msidcrl67.dll", Path.Combine(idcrlLibraryPath, "msidcrl67.dll"));
        // patcher_conf (unconditional)
        ApplySinglePatch("patcher_conf.ini", Path.Combine(idcrlLibraryPath, "patcher_conf.ini"));
    }

    public static void RevertPatch(string path, uint titleId)
    {
        if (titleId != 0)
        {
            TitleManager.Title title;
            if ((title = TitleManager.ParseConfigurationFromFolder(path)) == null)
            {
                MessageBox.Show("No title selected.");
                throw new InvalidOperationException();
            }
        
            if (!title.IsPatched())
            {
                MessageBox.Show("The title is not patched.");
                throw new InvalidOperationException();
            }
        
            File.Delete(Path.Combine(path, "redirector.asi"));
            File.Delete(Path.Combine(path, "msidcrl40.dll"));
        }
        else
        {
            File.Delete(Path.Combine(path, "xlive.dll"));
            File.Delete(Path.Combine(path, "msidcrl4x.dll"));

            if (File.Exists(Path.Combine(path, "xlive.dll.bak")))
                File.Move(Path.Combine(path, "xlive.dll.bak"), Path.Combine(path, "xlive.dll"));
        }
        
        File.Delete(Path.Combine(path, "msidcrl67.dll"));
        File.Delete(Path.Combine(path, "patcher_conf.ini"));
    }

    public static bool IsSystemPatched()
    {
        return File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86), "xlive.dll.bak"));
    }
    // util
    public static string GetLoaderName(
        IEnumerable<string> sourceList,
        IEnumerable<string> targetList)
    {
        var sourceSet = new HashSet<string>(
            sourceList,
            StringComparer.OrdinalIgnoreCase);

        return targetList
            .FirstOrDefault(sourceSet.Contains);
    }
}