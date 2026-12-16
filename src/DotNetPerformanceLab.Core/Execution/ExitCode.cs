namespace DotNetPerformanceLab.Core.Execution;

public enum ExitCode
{
    Success = 0,
    ExecutionFailed = 1,
    InvalidInvocation = 2,
    MissingPrerequisite = 3,
    TimedOut = 124,
    Cancelled = 130
}
