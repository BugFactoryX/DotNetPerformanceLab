namespace DotNetPerformanceLab.Workloads.Serialization;

public static class JsonDataWorkload
{
    public static JsonSerializerOptions CreateOptions() =>
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true };

    public static LabJsonContext CreateUnicodeContext()
    {
        var options = CreateOptions();
        options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        return new LabJsonContext(options);
    }

    public static DataSummary ReadBuffered(ReadOnlySpan<byte> input) =>
        DataSummary.FromRows(JsonSerializer.Deserialize(input, LabJsonContext.Default.DataRowArray) ?? []);

    public static DataSummary ReadDocument(ReadOnlyMemory<byte> input)
    {
        using var document = JsonDocument.Parse(input);
        if (document.RootElement.ValueKind == JsonValueKind.Null)
        {
            return default;
        }

        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Expected a JSON array.");
        }

        var summary = new DataSummary();
        foreach (var value in document.RootElement.EnumerateArray())
        {
            summary = summary.Add(RequireRow(value.Deserialize(LabJsonContext.Default.DataRow)));
        }

        return summary;
    }

    public static DataSummary ReadStream(Stream stream) =>
        DataSummary.FromRows(JsonSerializer.Deserialize(stream, LabJsonContext.Default.DataRowArray) ?? []);

    public static async ValueTask<DataSummary> ReadAsyncEnumerable(Stream stream, CancellationToken cancellationToken = default)
    {
        var summary = new DataSummary();
        await foreach (var row in JsonSerializer.DeserializeAsyncEnumerable(stream, LabJsonContext.Default.DataRow,
            cancellationToken: cancellationToken).ConfigureAwait(false))
        {
            summary = summary.Add(RequireRow(row));
        }

        return summary;
    }

    public static DataSummary ReadUtf8(ReadOnlySpan<byte> input, LabJsonContext context)
    {
        var reader = new Utf8JsonReader(input);
        if (!reader.Read())
        {
            throw new JsonException("Expected a JSON array.");
        }

        if (reader.TokenType == JsonTokenType.Null && !reader.Read())
        {
            return default;
        }

        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("Expected a JSON array.");
        }

        var summary = new DataSummary();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            summary = summary.Add(RequireRow(JsonSerializer.Deserialize(ref reader, context.DataRow)));
        }

        if (reader.TokenType != JsonTokenType.EndArray || reader.Read())
        {
            throw new JsonException("Expected the end of one JSON array.");
        }

        return summary;
    }

    public static DataSummary ReadText(string input, LabJsonContext context) =>
        DataSummary.FromRows(JsonSerializer.Deserialize(input, context.DataRowArray) ?? []);

    public static DataSummary ReadBytes(ReadOnlySpan<byte> input, LabJsonContext context) =>
        DataSummary.FromRows(JsonSerializer.Deserialize(input, context.DataRowArray) ?? []);

    public static byte[] WriteUtf8(DataRow[] input, LabJsonContext context)
    {
        var bytes = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(bytes, new JsonWriterOptions { Encoder = context.Options.Encoder }))
        {
            writer.WriteStartArray();
            foreach (var row in input)
            {
                writer.WriteStartObject();
                writer.WriteNumber("id"u8, row.Id);
                writer.WriteString("label"u8, row.Label);
                writer.WriteNumber("value"u8, row.Value);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        return bytes.WrittenSpan.ToArray();
    }

    private static DataRow RequireRow(DataRow? row) =>
        row ?? throw new JsonException("Each array element must be an object.");
}
