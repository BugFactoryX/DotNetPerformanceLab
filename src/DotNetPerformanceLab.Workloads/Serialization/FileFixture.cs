namespace DotNetPerformanceLab.Workloads.Serialization;

public sealed class FileFixture : IDisposable
{
    public const int MaximumBytes = 1_048_576;

    private readonly DirectoryInfo _directory;

    public FileFixture(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaximumBytes);
        Payload = new byte[size];
        for (var index = 0; index < size; index++)
        {
            Payload[index] = (byte)(' ' + index * 17 % 95);
        }

        _directory = Directory.CreateTempSubdirectory("DotNetPerformanceLab IO ő ");
        InputPath = Path.Combine(_directory.FullName, "input.txt");
        OutputPath = Path.Combine(_directory.FullName, "output.txt");
        try
        {
            File.WriteAllBytes(InputPath, Payload);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public string InputPath { get; }
    public string OutputPath { get; }
    public byte[] Payload { get; }

    public void Dispose()
    {
        if (Directory.Exists(_directory.FullName))
        {
            File.Delete(InputPath);
            File.Delete(OutputPath);
            _directory.Delete();
        }
    }
}
