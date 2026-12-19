using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using VPet_Simulator.MutiPlatform;

if (args.FirstOrDefault() == "--echo-arguments")
{
    Console.Write(JsonSerializer.Serialize(args.Skip(1).ToArray()));
    return;
}

string[] prefixes = ["", "-小黑", "-有 空格", "-引号\"宠物", "-wayland", "-特殊$`字符"];
string[] processPaths = ["/opt/VPet Desktop/VPet", "/usr/bin/dotnet", "/opt/.NET/DOTNET.EXE"];
const string assemblyPath = "/opt/VPet Desktop/VPet-Simulator.MutiPlatform.dll";
var cases = 0;

foreach (var processPath in processPaths)
foreach (var useWayland in new[] { false, true })
foreach (var prefix in prefixes)
{
    var info = PetProcessStartInfo.Create(processPath, assemblyPath, useWayland, prefix);
    var expected = new List<string>();
    if (processPath != processPaths[0])
        expected.Add(assemblyPath);
    if (useWayland)
        expected.Add("wayland");
    expected.Add("--prefix");
    expected.Add(prefix);

    Check(info.FileName == processPath, "Executable path changed.");
    Check(info.UseShellExecute, "Restart launch mode changed.");
    Check(info.Arguments == "", "Arguments must use ArgumentList.");
    Check(info.ArgumentList.SequenceEqual(expected), "Restart arguments differ from the expected list.");
    Check(MultiPetStore.ReadPrefixArgument(info.ArgumentList.ToArray()) == prefix,
        "Restart must explicitly select the current save, including the default save.");
    cases++;
}

// Exercise OS argument quoting through a child test process without starting VPet.
foreach (var useWayland in new[] { false, true })
foreach (var prefix in prefixes)
{
    var processPath = Environment.ProcessPath ?? throw new InvalidOperationException("Missing process path.");
    var testAssembly = Assembly.GetExecutingAssembly().Location;
    var info = PetProcessStartInfo.Create(processPath, testAssembly, useWayland, prefix);
    var expected = info.ArgumentList.ToList();
    var commandIndex = string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet",
        StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    expected.RemoveRange(0, commandIndex);
    info.ArgumentList.Insert(commandIndex, "--echo-arguments");
    info.UseShellExecute = false;
    info.RedirectStandardOutput = true;
    using var child = Process.Start(info) ?? throw new InvalidOperationException("Child process did not start.");
    if (!child.WaitForExit(10000))
    {
        child.Kill(entireProcessTree: true);
        throw new InvalidOperationException("Argument round-trip timed out.");
    }
    var received = JsonSerializer.Deserialize<string[]>(child.StandardOutput.ReadToEnd());
    Check(child.ExitCode == 0, "Child process failed.");
    Check(received != null && received.SequenceEqual(expected), "OS argument round-trip changed the arguments.");
    cases++;
}

Console.WriteLine($"Passed {cases} restart argument cases.");

static void Check(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
