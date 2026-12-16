namespace DotNetPerformanceLab.Workloads.Runtime;

public sealed class AlternateRuntimeOperation : RuntimeOperation
{
    public override int Transform(int value) => DispatchWorkload.Transform(value);
}
