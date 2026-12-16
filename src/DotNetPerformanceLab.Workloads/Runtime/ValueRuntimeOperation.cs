namespace DotNetPerformanceLab.Workloads.Runtime;

public readonly struct ValueRuntimeOperation : IRuntimeOperation
{
    public int Transform(int value) => DispatchWorkload.Transform(value);
}
