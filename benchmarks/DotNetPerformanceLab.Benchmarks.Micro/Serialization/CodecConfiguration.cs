namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

internal static class CodecConfiguration
{
    public static Newtonsoft.Json.JsonSerializerSettings CreateNewtonsoftSettings() =>
        new()
        {
            ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
            NullValueHandling = Newtonsoft.Json.NullValueHandling.Include,
            TypeNameHandling = Newtonsoft.Json.TypeNameHandling.None,
            MetadataPropertyHandling = Newtonsoft.Json.MetadataPropertyHandling.Ignore,
            DateParseHandling = Newtonsoft.Json.DateParseHandling.None,
            Culture = CultureInfo.InvariantCulture,
            MaxDepth = 64
        };

    public static RuntimeTypeModel CreateProtobufModel()
    {
        var model = RuntimeTypeModel.Create();
        model.Add(typeof(DataRow), false)
            .Add(1, nameof(DataRow.Id)).Add(2, nameof(DataRow.Label)).Add(3, nameof(DataRow.Value));
        model.Add(typeof(DataGroup), false).Add(1, nameof(DataGroup.Name)).Add(2, nameof(DataGroup.Items));
        model.Add(typeof(DataSnapshot), false)
            .Add(1, nameof(DataSnapshot.Name)).Add(2, nameof(DataSnapshot.Note)).Add(3, nameof(DataSnapshot.Groups));
        model.CompileInPlace();
        return model;
    }

    public static byte[] SerializeJson(DataSnapshot snapshot)
    {
        using var output = new MemoryStream();
        JsonSerializer.Serialize(output, snapshot, LabJsonContext.Default.DataSnapshot);
        return output.ToArray();
    }

    public static DataSnapshot DeserializeJson(byte[] bytes)
    {
        using var input = new MemoryStream(bytes, writable: false);
        return JsonSerializer.Deserialize(input, LabJsonContext.Default.DataSnapshot)
            ?? throw new JsonException("Expected a JSON snapshot.");
    }

    public static byte[] SerializeProtobuf(RuntimeTypeModel model, DataSnapshot snapshot)
    {
        using var output = new MemoryStream();
        model.Serialize(output, snapshot);
        return output.ToArray();
    }

    public static DataSnapshot DeserializeProtobuf(RuntimeTypeModel model, byte[] bytes)
    {
        using var input = new MemoryStream(bytes, writable: false);
        return model.Deserialize<DataSnapshot>(input);
    }
}
