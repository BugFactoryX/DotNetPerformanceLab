namespace DotNetPerformanceLab.Benchmarks.Micro.Text;

[MemoryDiagnoser]
public class BatchConstructionBenchmarks
{
    private string[] _fragments = [];

    [Params(8, 64, 512)]
    public int Size { get; set; }

    [GlobalSetup]
    public void SetUp() => _fragments = StringConstruction.CreateFragments(Size);

    [Benchmark(Baseline = true)]
    public string PlusLoop() => StringConstruction.Concatenate(_fragments);

    [Benchmark]
    public string Builder() => StringConstruction.Build(_fragments);

    [Benchmark]
    public string PresizedBuilder() => StringConstruction.BuildPresized(_fragments);

    [Benchmark]
    public string Concat() => StringConstruction.Concat(_fragments);
}
