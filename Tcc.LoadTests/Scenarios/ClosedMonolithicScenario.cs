using NBomber.CSharp;

namespace Tcc.LoadTests;

public class ClosedMonolithicScenario
{
    private static byte[] _fileBytes = [];

    private static void Setup()
    {
        string filePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../scripts/payload_20mb.json"));

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {Path.GetFullPath(filePath)}");
        }

        _fileBytes = File.ReadAllBytes(filePath);
    }
    public static void Run(string target = "both")
    {
        Setup();

        var client = new HttpClient() { Timeout = TimeSpan.FromSeconds(60) };
        string urlClassic = "http://localhost:5293/api/telemetry/classic";
        string urlOptimized = "http://localhost:5293/api/telemetry/optimized";

        if (target is "optimized" or "both")
        {
            var scenarioOptimizedClosed = Scenario.Create("load_test_optimized_closed", async context =>
            {
                using var jsonContent = new ByteArrayContent(_fileBytes);
                jsonContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(urlOptimized, jsonContent);

                return response.IsSuccessStatusCode
                    ? Response.Ok()
                    : Response.Fail();
            })
            .WithWarmUpDuration(TimeSpan.FromSeconds(30))
            .WithLoadSimulations(
                Simulation.RampingConstant(5, TimeSpan.FromMinutes(1)),
                Simulation.KeepConstant(5, TimeSpan.FromMinutes(1))
            );

            Console.WriteLine("[CLOSED SCENARIO] Starting Optimized Route Load Test...");
            NBomberRunner
                .RegisterScenarios(scenarioOptimizedClosed)
                .Run();
        }

        if (target is "classic" or "both")
        {
            var scenarioClassicClosed = Scenario.Create("load_test_classic_closed", async context =>
            {
                using var jsonContent = new ByteArrayContent(_fileBytes);
                jsonContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(urlClassic, jsonContent);

                return response.IsSuccessStatusCode
                    ? Response.Ok()
                    : Response.Fail();
            })
            .WithWarmUpDuration(TimeSpan.FromSeconds(30))
            .WithLoadSimulations(
                Simulation.RampingConstant(5, TimeSpan.FromMinutes(1)),
                Simulation.KeepConstant(5, TimeSpan.FromMinutes(1))
            );

            Console.WriteLine("[CLOSED SCENARIO] Starting Classic Route Load Test...");
            NBomberRunner
                .RegisterScenarios(scenarioClassicClosed)
                .Run();
        }
    }
}