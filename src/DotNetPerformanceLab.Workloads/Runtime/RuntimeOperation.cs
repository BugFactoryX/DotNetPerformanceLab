namespace DotNetPerformanceLab.Workloads.Runtime;

public abstract class RuntimeOperation : IRuntimeOperation
{
    public abstract int Transform(int value);
}
