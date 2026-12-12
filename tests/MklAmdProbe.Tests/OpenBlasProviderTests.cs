using System;
using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.Providers.LinearAlgebra;
using Xunit;

namespace MklAmdProbe.Tests;

[Collection(ProviderCollection.Name)]
public class OpenBlasProviderTests
{
    [Fact]
    public void OpenBlasProvider_CanBeLoaded()
    {
        Control.UseNativeOpenBLAS();
        var providerName = LinearAlgebraControl.Provider.GetType().FullName ?? string.Empty;

        Assert.Contains("OpenBlas", providerName, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void MatrixMultiply_ReturnsExpectedValues_WithOpenBlasProvider()
    {
        Control.UseNativeOpenBLAS();

        var a = Matrix<double>.Build.DenseOfArray(new double[,] { { 1, 2 }, { 3, 4 } });
        var b = Matrix<double>.Build.DenseOfArray(new double[,] { { 5, 6 }, { 7, 8 } });

        var c = a * b;

        Assert.Equal(19, c[0, 0], 12);
        Assert.Equal(22, c[0, 1], 12);
        Assert.Equal(43, c[1, 0], 12);
        Assert.Equal(50, c[1, 1], 12);
    }

    [Fact]
    public void ManagedProvider_IsAvailableAsFallback()
    {
        Control.UseManaged();
        var providerName = LinearAlgebraControl.Provider.GetType().FullName ?? string.Empty;

        Assert.Contains("Managed", providerName, StringComparison.OrdinalIgnoreCase);
    }
}
