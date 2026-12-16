namespace DotNetPerformanceLab.Workloads.Serialization;

public static class FileProcessingWorkload
{
    private const int BufferedChunkBytes = 1024;
    private static readonly UTF8Encoding AsciiFixtureEncoding = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    public static FileDigest ReadAllBytes(string path) => new FileDigest().Add(File.ReadAllBytes(path));

    public static FileDigest ReadAllText(string path) => new FileDigest().AddAscii(File.ReadAllText(path, AsciiFixtureEncoding));

    public static FileDigest ReadFileStream(string path, int bufferBytes)
    {
        using var stream = OpenRead(path, bufferBytes, asynchronous: false);
        return ReadBytes(stream, bufferBytes);
    }

    public static FileDigest ReadBufferedStream(string path, int bufferBytes)
    {
        ValidateBuffer(bufferBytes);
        using var file = OpenRead(path, 1, asynchronous: false);
        using var stream = new BufferedStream(file, bufferBytes);
        return ReadBytes(stream, BufferedChunkBytes);
    }

    public static FileDigest ReadTextStream(string path, int bufferBytes)
    {
        using var stream = OpenRead(path, bufferBytes, asynchronous: false);
        using var reader = new StreamReader(stream, AsciiFixtureEncoding, detectEncodingFromByteOrderMarks: false,
            bufferSize: bufferBytes, leaveOpen: true);
        var buffer = new char[bufferBytes];
        var digest = new FileDigest();
        int read;
        while ((read = reader.Read(buffer)) != 0)
        {
            digest = digest.AddAscii(buffer.AsSpan(0, read));
        }

        return digest;
    }

    public static async ValueTask<FileDigest> ReadFileStreamAsync(string path, int bufferBytes,
        CancellationToken cancellationToken = default)
    {
        await using var stream = OpenRead(path, bufferBytes, asynchronous: true);
        var buffer = new byte[bufferBytes];
        var digest = new FileDigest();
        int read;
        while ((read = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) != 0)
        {
            digest = digest.Add(buffer.AsSpan(0, read));
        }

        return digest;
    }

    public static void WriteAllBytes(string path, byte[] payload) => File.WriteAllBytes(path, payload);

    public static void WriteFileStream(string path, byte[] payload, int bufferBytes)
    {
        using var stream = OpenWrite(path, bufferBytes, asynchronous: false);
        WriteChunks(stream, payload, bufferBytes);
    }

    public static void WriteBufferedStream(string path, byte[] payload, int bufferBytes)
    {
        ValidateBuffer(bufferBytes);
        using var file = OpenWrite(path, 1, asynchronous: false);
        using var stream = new BufferedStream(file, bufferBytes);
        WriteChunks(stream, payload, BufferedChunkBytes);
    }

    public static async ValueTask WriteFileStreamAsync(string path, byte[] payload, int bufferBytes,
        CancellationToken cancellationToken = default)
    {
        ValidateBuffer(bufferBytes);
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = OpenWrite(path, bufferBytes, asynchronous: true);
        for (var offset = 0; offset < payload.Length; offset += bufferBytes)
        {
            var count = Math.Min(bufferBytes, payload.Length - offset);
            await stream.WriteAsync(payload.AsMemory(offset, count), cancellationToken).ConfigureAwait(false);
        }
    }

    private static FileStream OpenRead(string path, int bufferBytes, bool asynchronous)
    {
        ValidateBuffer(bufferBytes);
        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferBytes, Options(asynchronous));
    }

    private static FileStream OpenWrite(string path, int bufferBytes, bool asynchronous)
    {
        ValidateBuffer(bufferBytes);
        return new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, bufferBytes, Options(asynchronous));
    }

    private static FileOptions Options(bool asynchronous) =>
        FileOptions.SequentialScan | (asynchronous ? FileOptions.Asynchronous : FileOptions.None);

    private static void ValidateBuffer(int bufferBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bufferBytes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bufferBytes, FileFixture.MaximumBytes);
    }

    private static FileDigest ReadBytes(Stream stream, int chunkBytes)
    {
        var buffer = new byte[chunkBytes];
        var digest = new FileDigest();
        int read;
        while ((read = stream.Read(buffer)) != 0)
        {
            digest = digest.Add(buffer.AsSpan(0, read));
        }

        return digest;
    }

    private static void WriteChunks(Stream stream, byte[] payload, int chunkBytes)
    {
        for (var offset = 0; offset < payload.Length; offset += chunkBytes)
        {
            var count = Math.Min(chunkBytes, payload.Length - offset);
            stream.Write(payload.AsSpan(offset, count));
        }
    }
}
