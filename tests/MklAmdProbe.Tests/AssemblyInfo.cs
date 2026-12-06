using Xunit;

// Math.NET's provider choice is process-wide, so tests that switch providers must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
