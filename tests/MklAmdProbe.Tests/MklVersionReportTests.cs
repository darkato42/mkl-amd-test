using System;
using System.Diagnostics;
using System.Linq;
using MathNet.Numerics;
using MathNet.Numerics.Providers.LinearAlgebra;
using Xunit;

namespace MklAmdProbe.Tests;

/// <summary>
/// Records which MKL build Math.NET actually loaded, and from where.
/// MathNet.Numerics.MKL.Win-x64 ships its own MKL binaries, so a oneMKL install on the host
/// is not necessarily what runs. Output appears in the test log and the .trx file.
/// </summary>
[Collection(ProviderCollection.Name)]
public class MklVersionReportTests(ITestOutputHelper output)
{
    [Fact]
    public void Reports_LoadedMklBuild()
    {
        Control.UseNativeMKL();

        var description = LinearAlgebraControl.Provider.ToString() ?? string.Empty;
        output.WriteLine($"Provider: {description}");
        output.WriteLine($"Processor: {Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}");

        var mklModules = Process.GetCurrentProcess().Modules
            .Cast<ProcessModule>()
            .Where(m => m.ModuleName.Contains("mkl", StringComparison.OrdinalIgnoreCase)
                        && !m.ModuleName.StartsWith("MklAmdProbe", StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var m in mklModules)
        {
            output.WriteLine($"Module: {m.FileName} (file version {m.FileVersionInfo.FileVersion}, product version {m.FileVersionInfo.ProductVersion})");
        }

        Assert.Contains("MKL", description, StringComparison.OrdinalIgnoreCase);
        Assert.NotEmpty(mklModules);
    }
}
