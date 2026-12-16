namespace DotNetPerformanceLab.Benchmarks.Micro.Text;

[MemoryDiagnoser]
public class FixedConstructionBenchmarks
{
    private string _first = string.Empty;
    private string _second = string.Empty;
    private string _third = string.Empty;
    private string _fourth = string.Empty;

    [Params(4, 16)]
    public int FragmentLength { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var fragments = StringConstruction.CreateFragments(4, FragmentLength);
        _first = fragments[0];
        _second = fragments[1];
        _third = fragments[2];
        _fourth = fragments[3];
    }

    [Benchmark(Baseline = true)]
    public string Plus() => StringConstruction.ConcatenateFour(_first, _second, _third, _fourth);

    [Benchmark]
    public string Builder() => StringConstruction.BuildFour(_first, _second, _third, _fourth);

    [Benchmark]
    public string Interpolation() => StringConstruction.InterpolateFour(_first, _second, _third, _fourth);

    [Benchmark]
    public string Concat() => StringConstruction.ConcatFour(_first, _second, _third, _fourth);
}
