using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Cs2Admin
{
    internal static class BundledAddon
    {
        internal static void UpdateBeforeStart(Settings settings, string executable)
        {
            string installed = Settings.AddonFile(settings.Install);
            if (!File.Exists(installed)) return;

            byte[] bundled;
            using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("ServerDesk.Addon"))
            {
                if (resource == null) return;
                using (var content = new MemoryStream())
                {
                    resource.CopyTo(content);
                    bundled = content.ToArray();
                }
            }
            if (File.ReadAllBytes(installed).SequenceEqual(bundled)) return;

            string staged = installed + "." + Guid.NewGuid().ToString("N") + ".update";
            try
            {
                File.WriteAllBytes(staged, bundled);
                if (AssemblyName.GetAssemblyName(installed).Version >= AssemblyName.GetAssemblyName(staged).Version)
                    return;
                if (IsRunningFrom(executable))
                    throw new InvalidOperationException(settings.Language == "he" ?
                        "שרת מהתיקייה הזו עדיין פעיל. עצור אותו לפני הפעלת הגרסה עם התוסף המעודכן." :
                        "A server from this folder is still running. Stop it before launching with the updated add-on.");
                File.Replace(staged, installed, null);
            }
            finally { if (File.Exists(staged)) File.Delete(staged); }
        }

        private static bool IsRunningFrom(string executable)
        {
            bool inUse = false;
            foreach (var game in Process.GetProcessesByName("cs2"))
            {
                using (game)
                {
                    try
                    {
                        inUse |= !game.HasExited && string.Equals(game.MainModule.FileName, executable, StringComparison.OrdinalIgnoreCase);
                    }
                    catch (InvalidOperationException) { } // The process exited while being inspected.
                    catch (Win32Exception) { } // An unrelated process can belong to a different Windows session.
                }
            }
            return inUse;
        }
    }
}
