namespace DotNetPerformanceLab.Workloads.Runtime;

public sealed class PrimaryRuntimeOperation : RuntimeOperation
{
    public override int Transform(int value) => DispatchWorkload.Transform(value);
}
