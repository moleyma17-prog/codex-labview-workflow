using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public static class LabWorkflow
{
    static void Release(object o)
    {
        if (o != null && Marshal.IsComObject(o)) Marshal.ReleaseComObject(o);
    }

    static HashSet<string> Loaded(ILVApplication2019 app)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (object name in (Array)app.ExportedVIs) names.Add((string)name);
        return names;
    }

    static ILVVI2019 Open(ILVApplication2019 app, string path)
    {
        return (ILVVI2019)app.GetVIReference(path, "", false, 0);
    }

    static string Generate(ILVApplication2019 app, string dir)
    {
        string examples = Path.Combine(app.ApplicationDirectory,
            @"examples\Application Control\VI Scripting\Creating VIs");
        string sample = Path.Combine(examples, "Creating New VI From Scratch.vi");
        string dependency = Path.Combine(examples, "Test - SubVI Add.vi");
        foreach (string f in new[] { sample, dependency })
            if (!File.Exists(f)) throw new FileNotFoundException("Install NI scripting examples", f);

        var before = Loaded(app);
        foreach (string name in before)
            if (name.EndsWith(Path.GetFileName(sample)) || name.EndsWith(Path.GetFileName(dependency))
                || name.EndsWith("ArraySum.vi") || name.EndsWith("Addition.vi"))
                throw new Exception("Close the previous example first: " + name);

        ILVVI2019 generator = Open(app, sample);
        string created;
        try {
            generator.SetControlValue("Operation", (ushort)0);
            generator.Run(false);
            var names = Loaded(app);
            names.ExceptWith(before);
            names.RemoveWhere(n => !n.StartsWith("Untitled", StringComparison.OrdinalIgnoreCase));
            if (names.Count != 1) throw new Exception("Cannot identify a unique generated VI");
            created = new List<string>(names)[0];
        } finally { Release(generator); }

        string libPath = Path.Combine(dir, "Example.lvlib");
        string path = Path.Combine(dir, "Addition.vi");
        IAdditionLibrary lib = null;
        IAdditionProjectItem item = null;
        ILVVI2019 main = null, sub = null;
        try {
            lib = (IAdditionLibrary)((IAdditionApp)app).CreateLibrary(false);
            lib.Save(libPath);
            item = (IAdditionProjectItem)lib.AddItemFromMemory(created);
            main = (ILVVI2019)item.VI;
            sub = Open(app, dependency);
            sub.SaveInstrument(Path.Combine(dir, "ArraySum.vi"), false, false);
            main.SetControlValue("Array", new double[] {3, 4});
            main.MakeCurValueDefault();
            main.SaveInstrument(path, false, false);
            lib.Save(libPath);
            main.CloseFrontPanel();
        } finally { Release(sub); Release(main); Release(item); Release(lib); }
        foreach (string name in Loaded(app))
            if (name.EndsWith("Addition.vi")) throw new Exception("Generated VI still loaded");
        return path;
    }

    public static string Execute(string input, string dir)
    {
        var id = new Guid("9a872070-0a06-11d1-90b7-00a024ce2744");
        var app = (ILVApplication2019)Activator.CreateInstance(Type.GetTypeFromCLSID(id));
        ILVVI2019 vi = null;
        try {
            if (app.Version != "19.0" || app.Language != "en")
                throw new Exception("Expected LabVIEW 19.0 en, connected to " + app.Version + " " + app.Language);
            bool demo = String.IsNullOrEmpty(input);
            string path = demo ? Generate(app, dir) : input;
            uint raw;
            string version = app.GetVIVersion(path, out raw);
            vi = Open(app, path);
            if (!vi.EditMode || vi.BDSize <= 0 || vi.ExecState != 1)
                throw new Exception("VI must be editable, idle and runnable");
            string result = "File=" + Path.GetFileName(path) + " Version=" + version + " DiagramBytes=" + vi.BDSize;
            if (demo) {
                vi.GetControlValue("Numeric");
                vi.Run(false);
                double value = Convert.ToDouble(vi.GetControlValue("Numeric"));
                if (value != 7) throw new Exception("Expected 7, got " + value);
                result += " Reload=PASS [3,4] => 7 PASS";
            } else result += " Execution=SKIPPED";
            bool panel = app.PrintSetupCustomPanel, diagram = app.PrintSetupCustomDiagram;
            bool controls = app.PrintSetupCustomControls;
            try {
                app.PrintSetupCustomPanel = true;
                app.PrintSetupCustomDiagram = true;
                app.PrintSetupCustomControls = false;
                vi.PrintVIToHTML(Path.Combine(dir, "view.html"), false, 0, 0, 24, dir);
            } finally {
                app.PrintSetupCustomPanel = panel;
                app.PrintSetupCustomDiagram = diagram;
                app.PrintSetupCustomControls = controls;
            }
            return result;
        } finally { Release(vi); Release(app); }
    }
}
