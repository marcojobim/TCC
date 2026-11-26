using System.Net.Http.Json;
using NBomber.CSharp;

namespace Tcc.LoadTests;

public class FractionalScenario
{
    private static List<byte[]> _chunks = [];
    private static int _chunkIndex = -1;
    private static void Setup()
    {
        string filePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../telemetry.json"));

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {Path.GetFullPath(filePath)}");
        }

        byte[] fileBytes = File.ReadAllBytes(filePath);
        _chunks = TelemetryChunker.SplitIntoChunks(fileBytes);
    }
    public static void Run(string target = "both")
    {
        Setup();

        var client = new HttpClient() { Timeout = TimeSpan.FromSeconds(60) };
        string urlClassic = "http://localhost:5293/api/telemetry/classic";
        string urlOptimized = "http://localhost:5293/api/telemetry/optimized";

        if (target is "optimized" or "both")
        {
            _chunkIndex = -1;

            var scenarioOptimized = Scenario.Create("load_test_optimized_fractional", async context =>
            {
                int index = (Interlocked.Increment(ref _chunkIndex) & int.MaxValue) % _chunks.Count;
                byte[] chunk = _chunks[index];

                using var jsonContent = new ByteArrayContent(chunk);
                jsonContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(urlOptimized, jsonContent);

                return response.IsSuccessStatusCode
                    ? Response.Ok()
                    : Response.Fail();
            })
            .WithWarmUpDuration(TimeSpan.FromSeconds(30))
            .WithLoadSimulations(
                Simulation.RampingInject(rate: 200, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(1)),
                Simulation.Inject(rate: 200, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(1))
            );

            Console.WriteLine("Starting Optimized Route Fractional Load Test...");
            NBomberRunner
                .RegisterScenarios(scenarioOptimized)
                .Run();
        }

        if (target is "classic" or "both")
        {
            _chunkIndex = -1;

            var scenarioClassic = Scenario.Create("load_test_classic_fractional", async context =>
            {
                int index = (Interlocked.Increment(ref _chunkIndex) & int.MaxValue) % _chunks.Count;
                byte[] chunk = _chunks[index];

                using var jsonContent = new ByteArrayContent(chunk);
                jsonContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(urlClassic, jsonContent);

                return response.IsSuccessStatusCode
                    ? Response.Ok()
                    : Response.Fail();
            })
            .WithWarmUpDuration(TimeSpan.FromSeconds(30))
            .WithLoadSimulations(
                Simulation.RampingInject(rate: 200, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(1)),
                Simulation.Inject(rate: 200, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(1))
            );

            Console.WriteLine("Starting Classic Route Fractional Load Test...");
            NBomberRunner
                .RegisterScenarios(scenarioClassic)
                .Run();
        }
    }
}