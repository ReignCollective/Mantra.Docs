// Compiles every C# example in the docs against the real Mantra.Engine, so no page can show code that does not build.
//
//     dotnet run tools/verify-examples.cs
//
// Run it from the Mantra.Docs folder, with the Mantra repositories cloned beside it (../Mantra, ../Mantra.Graphics,
// ../Mantra.UI), the same layout Mantra itself builds from. Pass another path to Mantra.Engine.csproj as the first
// argument if yours is elsewhere. The official plugins in Mantra's plugins/ folder (Networking) are referenced too,
// with their defines, as in a project that turns them on.
//
// Rules for writers:
//   - Every ```csharp block in manual/ is a complete script file: its usings, then its classes. It is compiled as is,
//     with the same settings as a game project's scripts (implicit usings and nullable on).
//   - A block that is only a piece of code (a line or two to show a call) goes right under an HTML comment
//     <!-- fragment --> and is skipped.
//   - Each block gets its own namespace, so two pages may both have a class called Player. It is outside Mantra.*
//     on purpose: inside it, Graphics would mean the Mantra.Graphics namespace, not the Graphics settings class.

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

string docsRoot = Directory.GetCurrentDirectory();
string manual = Path.Combine(docsRoot, "manual");
if (!Directory.Exists(manual))
{
    Console.Error.WriteLine("Run this from the Mantra.Docs folder (the one with manual/ in it).");
    return 2;
}

string engineProject = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.GetFullPath(Path.Combine(docsRoot, "..", "Mantra", "src", "Mantra.Engine", "Mantra.Engine.csproj"));
if (!File.Exists(engineProject))
{
    Console.Error.WriteLine($"Mantra.Engine.csproj not found at {engineProject}. Clone Mantra beside Mantra.Docs, or pass its path.");
    return 2;
}

string work = Path.Combine(docsRoot, "obj", "examples");
if (Directory.Exists(work))
    Directory.Delete(work, recursive: true);
Directory.CreateDirectory(work);

var fence = new Regex(@"^```csharp\s*\n(.*?)^```", RegexOptions.Singleline | RegexOptions.Multiline);
var sources = new Dictionary<string, (string Page, int Line)>();
int skipped = 0;

foreach (string page in Directory.EnumerateFiles(manual, "*.md", SearchOption.AllDirectories).Order())
{
    string text = File.ReadAllText(page).Replace("\r\n", "\n");
    string relative = Path.GetRelativePath(docsRoot, page).Replace('\\', '/');

    foreach (Match match in fence.Matches(text))
    {
        int line = text[..match.Index].Count(c => c == '\n') + 1;
        string before = text[..match.Index].TrimEnd();
        if (before.EndsWith("<!-- fragment -->", StringComparison.Ordinal))
        {
            skipped++;
            continue;
        }

        string code = match.Groups[1].Value;
        string name = $"Example{sources.Count + 1:000}";
        string file = Path.Combine(work, name + ".cs");

        // A namespace per block, after the usings, unless the example declares its own.
        if (!Regex.IsMatch(code, @"^\s*namespace\s", RegexOptions.Multiline))
        {
            string[] lines = code.Split('\n');
            int insertAt = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                string l = lines[i].Trim();
                if (l.StartsWith("using ", StringComparison.Ordinal) && l.EndsWith(';'))
                    insertAt = i + 1;
                else if (l.Length > 0 && !l.StartsWith("//", StringComparison.Ordinal))
                    break;
            }

            var list = lines.ToList();
            list.Insert(insertAt, $"namespace DocsExamples.{name};");
            code = string.Join('\n', list);
        }

        // Map compiler lines back to the page: #line puts errors at the markdown file's own line numbers.
        File.WriteAllText(file, $"#line {line + 1} \"{Path.GetFullPath(page)}\"\n" + code);
        sources[name] = (relative, line);
    }
}

// The official plugins' runtime projects, so pages about them can use their classes (and their defines, as a game
// with them turned on has).
string pluginsFolder = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(engineProject)!, "..", "..", "plugins"));
string[] officialPlugins = Directory.Exists(pluginsFolder)
    ? Directory.GetDirectories(pluginsFolder)
        .Select(d => Path.Combine(d, Path.GetFileName(d) + ".csproj"))
        .Where(p => File.Exists(p) && File.Exists(Path.Combine(Path.GetDirectoryName(p)!, "plugin.json")))
        .Order(StringComparer.Ordinal)
        .ToArray()
    : [];
string pluginReferences = string.Join("\n        ", officialPlugins.Select(p => $"<ProjectReference Include=\"{p}\" />"));
string pluginDefines = string.Join(";", officialPlugins.Select(p =>
    "MANTRA_PLUGIN_" + Regex.Match(File.ReadAllText(Path.Combine(Path.GetDirectoryName(p)!, "plugin.json")), "\"id\"\\s*:\\s*\"([^\"]+)\"").Groups[1].Value
        .ToUpperInvariant().Replace('.', '_').Replace('-', '_')));   // as PluginManifest.ScriptDefine

File.WriteAllText(Path.Combine(work, "Examples.csproj"), $"""
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <TargetFramework>net10.0</TargetFramework>
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
        <LangVersion>latest</LangVersion>
        <OutputType>Library</OutputType>
        <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
        <NoWarn>CS1591</NoWarn>
        <DefineConstants>$(DefineConstants);{pluginDefines}</DefineConstants>
      </PropertyGroup>
      <ItemGroup>
        <ProjectReference Include="{engineProject}" />
        {pluginReferences}
      </ItemGroup>
    </Project>
    """);

Console.WriteLine($"Compiling {sources.Count} examples ({skipped} fragments skipped) against {engineProject}");

var build = Process.Start(new ProcessStartInfo("dotnet", ["build", Path.Combine(work, "Examples.csproj"), "-nologo", "-clp:NoSummary", "-v:q"])
{
    RedirectStandardOutput = true,
    RedirectStandardError = true,
})!;
string output = build.StandardOutput.ReadToEnd() + build.StandardError.ReadToEnd();
build.WaitForExit();

// Only the examples' own messages matter; warnings from the engine build are not ours.
var ours = output.Split('\n')
    .Where(l => l.Contains(".md(", StringComparison.Ordinal) && (l.Contains(": error ") || l.Contains(": warning ")))
    .Select(l => Regex.Replace(l.Trim(), @"\s*\[[^\]]*\.csproj\]$", ""))
    .Select(l => l.StartsWith(docsRoot, StringComparison.Ordinal) ? l[(docsRoot.Length + 1)..].Replace('\\', '/') : l)
    .Distinct()
    .ToList();

foreach (string l in ours)
    Console.WriteLine(l);

if (build.ExitCode != 0)
{
    if (ours.Count == 0)
        Console.WriteLine(output);
    Console.WriteLine("FAILED: some examples do not compile.");
    return 1;
}

int warnings = ours.Count(l => l.Contains(": warning "));
Console.WriteLine($"OK: all {sources.Count} examples compile{(warnings > 0 ? $" ({warnings} warnings)" : "")}.");
return 0;
