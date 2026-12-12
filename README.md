# mkl-amd-test

Validation project for MathNet native-provider performance on an AMD Windows host.

## What this repo contains

- `tests/MklAmdProbe.Tests`: xUnit v3 smoke tests
  - verifies the MKL and OpenBLAS providers can load, and that Managed is available as a fallback
  - checks matrix multiply correctness on each native provider
- `bench/MklAmdBench`: **BenchmarkDotNet** benchmark app
  - compares Managed vs MKL vs OpenBLAS
  - workloads: GEMM multiply, LU solve, QR solve, Cholesky factorization
- `reports/`: captured outputs from the target AMD VM

## Target host used

- OS: Windows 11
- CPU: AMD Ryzen 7 7840HS (AuthenticAMD)
- Runtime: .NET 10 SDK (the captured reports below were produced on .NET 8)

## Dependencies

- .NET 10 (LTS)
- `BenchmarkDotNet` 0.15.8
- `xunit.v3` 4.0.4 on Microsoft.Testing.Platform (opted in via `global.json`)
- `MathNet.Numerics` 5.0.0
- `MathNet.Numerics.MKL.Win-x64` 3.0.0
- `MathNet.Numerics.Providers.OpenBLAS` 5.0.0
- `MathNet.Numerics.OpenBLAS.Win` 0.3.0-beta1 (active benchmark config)
- Visual C++ Redistributable x64 (`Microsoft.VCRedist.2015+.x64`)

## Run tests

```bash
dotnet test --project tests/MklAmdProbe.Tests --runtime win-x64 --report-xunit-trx --report-xunit-trx-filename amd-mkl-tests.trx
```

## Run benchmarks (BenchmarkDotNet)

```bash
cd bench/MklAmdBench
dotnet run -c Release -r win-x64
```

BenchmarkDotNet artifacts are generated under:
- `bench/MklAmdBench/BenchmarkDotNet.Artifacts/results/`

## CI

`.github/workflows/dotnet-ci.yml` runs the tests on every push and pull request. GitHub's Windows runners are not AMD-specific and timings there are noisy, so the benchmark only runs when the workflow is started by hand with **run_benchmark** ticked. Dependabot keeps NuGet packages and Actions up to date.

## Latest BenchmarkDotNet summary (ShortRun, captured on .NET 8 / BenchmarkDotNet 0.14.0)

Source: `reports/benchmarkdotnet/MklAmdBench.LinearAlgebraProviderBenchmarks-report-github.md`

- Gemm_Multiply
  - Managed: 39.209 ms
  - MKL: 2.982 ms (**13.15x speedup vs Managed**)
  - OpenBLAS: 5.028 ms (**7.80x speedup vs Managed**)
- LU_Solve
  - Managed: 33.566 ms
  - MKL: 1.280 ms (**26.22x**)
  - OpenBLAS: 5.924 ms (**5.67x**)
- QR_Solve
  - Managed: 75.078 ms
  - MKL: 6.227 ms (**12.06x**)
  - OpenBLAS: 71.070 ms (**1.06x**)
- Cholesky_Factor
  - Managed: 21.813 ms
  - MKL: 1.672 ms (**13.05x**)
  - OpenBLAS: 5.403 ms (**4.04x**)

## Stable OpenBLAS 0.2.0 compatibility check (brief)

- Latest stable `MathNet.Numerics.OpenBLAS.Win` found: **0.2.0**
- Trial result on this setup (`.NET 8` + `MathNet 5`): `OpenBlasLoaded=False` (provider fell back to Managed)
- Evidence file: `reports/benchmark-openblas-stable-0.2.0.txt`
- Therefore this repo keeps `0.3.0-beta1` for working OpenBLAS benchmarks.

## AMD support notes

Runtime verification confirms MKL works on AMD CPUs in practice. Note that Math.NET loads the MKL bundled in `MathNet.Numerics.MKL.Win-x64` (MKL 2022.0), not a oneMKL installed on the host; CI prints the loaded build in the "Show loaded MKL build" step. For caveats and version policy, see:

- `reports/amd-support-analysis.md`

## License

[MIT](LICENSE)
