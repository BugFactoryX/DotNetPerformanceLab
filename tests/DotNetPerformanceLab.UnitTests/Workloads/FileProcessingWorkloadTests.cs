namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class FileProcessingWorkloadTests
{
    [Theory]
    [InlineData(0, 4096)]
    [InlineData(31, 4096)]
    [InlineData(4096, 65536)]
    [InlineData(FileFixture.MaximumBytes, 4096)]
    [InlineData(FileFixture.MaximumBytes, 65536)]
    public async Task FileVariantsPreserveAllDataAndReleaseTheFixture(int size, int buffer)
    {
        string directory;
        using (var fixture = new FileFixture(size))
        {
            directory = Path.GetDirectoryName(fixture.InputPath)!;
            var expected = new FileDigest(size, fixture.Payload.Sum(value => (long)value));

            Assert.Equal(expected, FileProcessingWorkload.ReadAllBytes(fixture.InputPath));
            Assert.Equal(expected, FileProcessingWorkload.ReadAllText(fixture.InputPath));
            Assert.Equal(expected, FileProcessingWorkload.ReadFileStream(fixture.InputPath, buffer));
            Assert.Equal(expected, FileProcessingWorkload.ReadBufferedStream(fixture.InputPath, buffer));
            Assert.Equal(expected, FileProcessingWorkload.ReadTextStream(fixture.InputPath, buffer));
            Assert.Equal(expected, await FileProcessingWorkload.ReadFileStreamAsync(fixture.InputPath, buffer));
            using (var exclusive = File.Open(fixture.InputPath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                Assert.Equal(size, exclusive.Length);
            }

            FileProcessingWorkload.WriteAllBytes(fixture.OutputPath, fixture.Payload);
            Assert.Equal(fixture.Payload, File.ReadAllBytes(fixture.OutputPath));
            FileProcessingWorkload.WriteFileStream(fixture.OutputPath, fixture.Payload, buffer);
            Assert.Equal(fixture.Payload, File.ReadAllBytes(fixture.OutputPath));
            FileProcessingWorkload.WriteBufferedStream(fixture.OutputPath, fixture.Payload, buffer);
            Assert.Equal(fixture.Payload, File.ReadAllBytes(fixture.OutputPath));
            await FileProcessingWorkload.WriteFileStreamAsync(fixture.OutputPath, fixture.Payload, buffer);
            Assert.Equal(fixture.Payload, File.ReadAllBytes(fixture.OutputPath));
        }

        Assert.False(Directory.Exists(directory));
    }

    [Fact]
    public async Task InvalidBufferAndCancelledWriteLeaveTheExistingFileIntact()
    {
        using var fixture = new FileFixture(31);
        File.WriteAllBytes(fixture.OutputPath, [1, 2, 3]);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => FileProcessingWorkload.WriteBufferedStream(fixture.OutputPath, fixture.Payload, 0));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => FileProcessingWorkload.WriteFileStreamAsync(fixture.OutputPath, fixture.Payload, 4096, cancellation.Token).AsTask());
        Assert.Equal(new byte[] { 1, 2, 3 }, File.ReadAllBytes(fixture.OutputPath));
    }

    [Fact]
    public void FileFixtureCanBeDisposedTwice()
    {
        using var fixture = new FileFixture(0);
        fixture.Dispose();

        Assert.False(Directory.Exists(Path.GetDirectoryName(fixture.InputPath)!));
    }

    [Fact]
    public void FileFixtureBoundsTheRequestedSize()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FileFixture(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FileFixture(FileFixture.MaximumBytes + 1));
    }
}
