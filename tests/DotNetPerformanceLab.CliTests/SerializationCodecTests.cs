namespace DotNetPerformanceLab.CliTests;

public sealed class SerializationCodecTests
{
    [Theory]
    [InlineData(DataShape.Dto)]
    [InlineData(DataShape.Nested)]
    [InlineData(DataShape.LargeGraph)]
    public void JsonLibrariesPreserveTheSameContractAndCrossReadEachOutput(DataShape shape)
    {
        var sample = DataFixture.Create(shape);
        var type = sample.GetType();
        var system = JsonDataWorkload.CreateOptions();
        var newtonsoft = CodecConfiguration.CreateNewtonsoftSettings();

        var systemJson = JsonSerializer.Serialize(sample, type, system);
        var newtonsoftJson = Newtonsoft.Json.JsonConvert.SerializeObject(sample, type, newtonsoft);
        var readBySystem = JsonSerializer.Deserialize(newtonsoftJson, type, system);
        var readByNewtonsoft = Newtonsoft.Json.JsonConvert.DeserializeObject(systemJson, type, newtonsoft);

        AssertJsonEqual(systemJson, newtonsoftJson);
        AssertJsonEqual(systemJson, JsonSerializer.Serialize(readBySystem, type, system));
        AssertJsonEqual(systemJson, JsonSerializer.Serialize(readByNewtonsoft, type, system));
    }

    [Fact]
    public void ReflectionAndGeneratedJsonShareTheUnicodeAndNullContract()
    {
        var snapshot = DataFixture.CreateSnapshot(16, unicode: true);
        var options = JsonDataWorkload.CreateOptions();
        var context = LabJsonContext.Default.DataSnapshot;

        var reflected = JsonSerializer.SerializeToUtf8Bytes(snapshot, options);
        var generated = JsonSerializer.SerializeToUtf8Bytes(snapshot, context);
        var reflectedResult = JsonSerializer.Deserialize<DataSnapshot>(generated, options);
        var generatedResult = JsonSerializer.Deserialize(reflected, context);

        Assert.Equal(reflected, generated);
        Assert.Equal(generated, JsonSerializer.SerializeToUtf8Bytes(reflectedResult, context));
        Assert.Equal(reflected, JsonSerializer.SerializeToUtf8Bytes(generatedResult, options));
        Assert.Null(generatedResult?.Note);
        Assert.Contains("東京", generatedResult?.Groups[0].Items[1].Label);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(512)]
    [InlineData(DataFixture.MaximumRows)]
    public void ProtobufAndJsonRoundTripTheSameNamesNullsAndCollections(int size)
    {
        var model = CodecConfiguration.CreateProtobufModel();
        var original = DataFixture.CreateSnapshot(size, unicode: true);
        var json = CodecConfiguration.SerializeJson(original);
        var binary = CodecConfiguration.SerializeProtobuf(model, original);

        var fromJson = CodecConfiguration.DeserializeJson(json);
        var fromBinary = CodecConfiguration.DeserializeProtobuf(model, binary);

        Assert.Equal(json, CodecConfiguration.SerializeJson(fromJson));
        Assert.Equal(json, CodecConfiguration.SerializeJson(fromBinary));
    }

    [Fact]
    public void ProtobufReaderSkipsAnUnknownOptionalField()
    {
        var model = CodecConfiguration.CreateProtobufModel();
        var original = DataFixture.CreateSnapshot(16);
        var encoded = CodecConfiguration.SerializeProtobuf(model, original);
        byte[] additionalField = [0x78, 0x01];
        byte[] newerPayload = [.. encoded, .. additionalField];

        var decoded = CodecConfiguration.DeserializeProtobuf(model, newerPayload);

        Assert.Equal(CodecConfiguration.SerializeJson(original), CodecConfiguration.SerializeJson(decoded));
    }

    [Fact]
    public void CodecsRejectMalformedPayloads()
    {
        Assert.Throws<JsonException>(() => CodecConfiguration.DeserializeJson("{"u8.ToArray()));
        Assert.ThrowsAny<Newtonsoft.Json.JsonException>(() =>
            Newtonsoft.Json.JsonConvert.DeserializeObject<DataSnapshot>("{", CodecConfiguration.CreateNewtonsoftSettings()));
        var model = CodecConfiguration.CreateProtobufModel();
        var error = Record.Exception(() => CodecConfiguration.DeserializeProtobuf(model, [0x0a, 0x04, 0x41]));
        Assert.True(error is EndOfStreamException or ProtoBuf.ProtoException, error?.ToString());
    }

    private static void AssertJsonEqual(string left, string right)
    {
        using var first = JsonDocument.Parse(left);
        using var second = JsonDocument.Parse(right);
        Assert.True(JsonElement.DeepEquals(first.RootElement, second.RootElement));
    }
}
