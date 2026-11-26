using BenchmarkDotNet;
using BenchmarkDotNet.Attributes;
using Tcc.Api.Models;
using Tcc.Api.Services;

[MemoryDiagnoser]
public class TelemetryBenchmark
{
    private ClassicTelemetryService _classic;
    private OptimizedTelemetryService _optimized;
    private static byte[] _fileBytes;

    [GlobalSetup]
    public void Setup()
    {
        string filePath = FindFileUpwards("scripts/payload_50mb.json");

        _fileBytes = File.ReadAllBytes(filePath);
        _classic = new ClassicTelemetryService();
        _optimized = new OptimizedTelemetryService();
    }

    private static string FindFileUpwards(string fileName)
    {
        var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

        while (dir != null)
        {
            string candidate = Path.Combine(dir.FullName, fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
            dir = dir.Parent;
        }
        throw new FileNotFoundException("File not found");
    }

    [Benchmark(Baseline = true)]
    public async Task Classic()
    {
        using var stream = new MemoryStream(_fileBytes);
        await _classic.Process(stream);
    }

    [Benchmark]
    public async Task Optimized()
    {
        using var stream = new MemoryStream(_fileBytes);
        await _optimized.Process(stream);
    }
}