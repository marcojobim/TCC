using System.Text.Json;

namespace Tcc.LoadTests;

public static class TelemetryChunker
{
    public static List<byte[]> SplitIntoChunks(byte[] rawJsonBytes, int chunkSize = 200)
    {
        using var document = JsonDocument.Parse(rawJsonBytes);
        var root = document.RootElement;

        var chunks = new List<byte[]>();
        var currentChunk = new List<JsonElement>(chunkSize);

        foreach (var item in root.EnumerateArray())
        {
            currentChunk.Add(item.Clone());

            if (currentChunk.Count >= chunkSize)
            {
                chunks.Add(JsonSerializer.SerializeToUtf8Bytes(currentChunk));
                currentChunk.Clear();
            }
        }

        if (currentChunk.Count > 0)
        {
            chunks.Add(JsonSerializer.SerializeToUtf8Bytes(currentChunk));
        }

        return chunks;
    }
}