namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class JsonDataWorkloadTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(16, false)]
    [InlineData(256, true)]
    [InlineData(DataFixture.MaximumRows, true)]
    public async Task AllProcessingPathsAggregateTheSameRows(int size, bool unicode)
    {
        var rows = DataFixture.CreateRows(size, unicode);
        var context = JsonDataWorkload.CreateUnicodeContext();
        var text = JsonSerializer.Serialize(rows, context.DataRowArray);
        var bytes = Encoding.UTF8.GetBytes(text);
        var expected = DataSummary.FromRows(rows);
        using var bufferedStream = new MemoryStream(bytes, writable: false);
        using var chunkedStream = new ChunkedMemoryStream(bytes);

        Assert.Equal(expected, JsonDataWorkload.ReadText(text, context));
        Assert.Equal(expected, JsonDataWorkload.ReadBuffered(bytes));
        Assert.Equal(expected, JsonDataWorkload.ReadDocument(bytes));
        Assert.Equal(expected, JsonDataWorkload.ReadUtf8(bytes, context));
        Assert.Equal(expected, JsonDataWorkload.ReadStream(bufferedStream));
        Assert.Equal(expected, await JsonDataWorkload.ReadAsyncEnumerable(chunkedStream));
        Assert.True(bufferedStream.CanRead);
        Assert.True(chunkedStream.CanRead);
        Assert.True(chunkedStream.ReadCalls > 1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Utf8WriterRetainsNullEmptyAndUnicodeValues(bool unicode)
    {
        var rows = DataFixture.CreateRows(16, unicode);
        var context = JsonDataWorkload.CreateUnicodeContext();
        var text = JsonSerializer.Serialize(rows, context.DataRowArray);
        var expected = Encoding.UTF8.GetBytes(text);

        var direct = JsonDataWorkload.WriteUtf8(rows, context);

        Assert.Equal(expected, direct);
        Assert.Equal(expected, JsonSerializer.SerializeToUtf8Bytes(rows, context.DataRowArray));
        Assert.Equal(rows, JsonSerializer.Deserialize(direct, context.DataRowArray));
        Assert.Null(rows[0].Label);
        Assert.Empty(rows[11].Label!);
        Assert.Equal(unicode, direct.Any(value => value > 127));
    }

    [Theory]
    [InlineData("")]
    [InlineData("[null]")]
    [InlineData("[{}]x")]
    [InlineData("null []")]
    [InlineData("[{\"id\":\"invalid\"}]")]
    public async Task AllAggregationPathsRejectAnInvalidArray(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        using var stream = new MemoryStream(bytes, writable: false);
        using var chunkedStream = new ChunkedMemoryStream(bytes);

        Assert.ThrowsAny<JsonException>(() => JsonDataWorkload.ReadBuffered(bytes));
        Assert.ThrowsAny<JsonException>(() => JsonDataWorkload.ReadDocument(bytes));
        Assert.ThrowsAny<JsonException>(() => JsonDataWorkload.ReadUtf8(bytes, LabJsonContext.Default));
        Assert.ThrowsAny<JsonException>(() => JsonDataWorkload.ReadStream(stream));
        await Assert.ThrowsAnyAsync<JsonException>(() => JsonDataWorkload.ReadAsyncEnumerable(chunkedStream).AsTask());
        Assert.True(stream.CanRead);
        Assert.True(chunkedStream.CanRead);
    }

    [Fact]
    public async Task NullRootRepresentsAnEmptySequence()
    {
        var bytes = " null "u8.ToArray();
        using var bufferedStream = new MemoryStream(bytes, writable: false);
        using var chunkedStream = new ChunkedMemoryStream(bytes);
        var expected = new DataSummary();

        Assert.Equal(expected, JsonDataWorkload.ReadText("null", LabJsonContext.Default));
        Assert.Equal(expected, JsonDataWorkload.ReadBytes(bytes, LabJsonContext.Default));
        Assert.Equal(expected, JsonDataWorkload.ReadBuffered(bytes));
        Assert.Equal(expected, JsonDataWorkload.ReadDocument(bytes));
        Assert.Equal(expected, JsonDataWorkload.ReadUtf8(bytes, LabJsonContext.Default));
        Assert.Equal(expected, JsonDataWorkload.ReadStream(bufferedStream));
        Assert.Equal(expected, await JsonDataWorkload.ReadAsyncEnumerable(chunkedStream));
    }

    [Fact]
    public async Task IncrementalCancellationPreservesCallerOwnership()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var bytes = "[{\"id\":1}]"u8.ToArray();
        using var stream = new ChunkedMemoryStream(bytes);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => JsonDataWorkload.ReadAsyncEnumerable(stream, cancellation.Token).AsTask());
        Assert.True(stream.CanRead);
    }

    [Fact]
    public void TextAggregationRejectsANullArgument()
    {
        Assert.Throws<ArgumentNullException>(() => JsonDataWorkload.ReadText(null!, LabJsonContext.Default));
    }

    private sealed class ChunkedMemoryStream(byte[] bytes) : MemoryStream(bytes, writable: false)
    {
        public int ReadCalls { get; private set; }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            ReadCalls++;
            return base.ReadAsync(buffer[..Math.Min(buffer.Length, 7)], cancellationToken);
        }
    }
}
