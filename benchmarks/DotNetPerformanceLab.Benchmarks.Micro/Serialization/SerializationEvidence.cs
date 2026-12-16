namespace DotNetPerformanceLab.Benchmarks.Micro.Serialization;

internal static class SerializationEvidence
{
    public static void Payload(string format, int bytes) =>
        Console.WriteLine(FormattableString.Invariant($"ETAP6-Payload format={format} bytes={bytes}"));
}
