namespace DotNetPerformanceLab.Benchmarks.Micro.Memory;

[MemoryDiagnoser]
public class SegmentParseBenchmarks
{
    private string _input = string.Empty;

    [Params(16, 256, 4096)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _input = SegmentParser.CreateInput(Size);

    [Benchmark(Baseline = true)]
    public ParseResult Split() => SegmentParser.ParseSplit(_input);

    [Benchmark]
    public ParseResult Substring() => SegmentParser.ParseSubstring(_input);

    [Benchmark]
    public ParseResult Span() => SegmentParser.ParseSpan(_input);
}
