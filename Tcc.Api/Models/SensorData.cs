namespace Tcc.Api.Models
{
    public class SensorData
    {
        public DateTime Timestamp { get; init; }
        public double Value { get; init; }
        public string? Status { get; init; }
    }
}