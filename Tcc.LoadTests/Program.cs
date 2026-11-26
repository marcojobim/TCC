using Tcc.LoadTests;

public class Program
{
    public static async Task Main()
    {

        MonolithicScenario.Run("classic");

        // ClosedMonolithicScenario.Run("classic");
    }
}