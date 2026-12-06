namespace MklAmdProbe.Tests;

/// <summary>
/// Math.NET's provider choice is process-wide, so every test that switches providers
/// joins this collection and runs one at a time.
/// </summary>
public static class ProviderCollection
{
    public const string Name = "NativeProviders";
}
