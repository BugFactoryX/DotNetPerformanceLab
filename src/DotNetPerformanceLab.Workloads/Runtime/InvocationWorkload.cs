namespace DotNetPerformanceLab.Workloads.Runtime;

public static class InvocationWorkload
{
    private const BindingFlags TargetFlags = BindingFlags.Public | BindingFlags.Static;
    private static readonly Type[] ParameterTypes = [typeof(int)];

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Mix(int value) => unchecked((value * 17) ^ 421);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Offset(int value) => unchecked(value + 17);

    public static MethodInfo ResolveByName(string name) =>
        typeof(InvocationWorkload).GetMethod(name, TargetFlags) ?? throw new MissingMethodException(name);

    public static MethodInfo ResolveBySignature(string name) =>
        typeof(InvocationWorkload).GetMethod(name, TargetFlags, ParameterTypes) ?? throw new MissingMethodException(name);

    public static Func<int, int> BindDelegate(MethodInfo method) => method.CreateDelegate<Func<int, int>>();

    public static Func<int, int> CompileExpression(MethodInfo method)
    {
        var value = Expression.Parameter(typeof(int), "value");
        return Expression.Lambda<Func<int, int>>(Expression.Call(method, value), value).Compile();
    }

    public static long SumDirect(int[] input)
    {
        long result = 0;
        foreach (var value in input)
        {
            result += Mix(value);
        }

        return result;
    }

    public static long SumWithLookup(int[] input)
    {
        long result = 0;
        foreach (var value in input)
        {
            result += Invoke(ResolveByName(nameof(Mix)), value);
        }

        return result;
    }

    public static long SumWithReflection(int[] input, MethodInfo method)
    {
        long result = 0;
        foreach (var value in input)
        {
            result += Invoke(method, value);
        }

        return result;
    }

    public static long SumWithDelegate(int[] input, Func<int, int> target)
    {
        long result = 0;
        foreach (var value in input)
        {
            result += target(value);
        }

        return result;
    }

    private static int Invoke(MethodInfo method, int value) => (int)method.Invoke(null, [value])!;
}
