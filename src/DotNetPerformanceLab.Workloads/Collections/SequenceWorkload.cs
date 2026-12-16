namespace DotNetPerformanceLab.Workloads.Collections;

public static class SequenceWorkload
{
    public static int[] CreateInput(int length) =>
        Enumerable.Range(0, length).Select(static index => (index * 17 + 3) & 4095).ToArray();

    public static int[] FilterWithLinq(int[] input) => input.Where(Keep).ToArray();

    public static int[] FilterWithFor(int[] input)
    {
        var result = new List<int>();
        for (var index = 0; index < input.Length; index++)
        {
            var value = input[index];
            if (Keep(value))
            {
                result.Add(value);
            }
        }

        return result.ToArray();
    }

    public static int[] FilterWithForeach(int[] input)
    {
        var result = new List<int>();
        foreach (var value in input)
        {
            if (Keep(value))
            {
                result.Add(value);
            }
        }

        return result.ToArray();
    }

    public static int[] ProjectWithLinq(int[] input) => input.Select(Project).ToArray();

    public static int[] ProjectWithFor(int[] input)
    {
        var result = new int[input.Length];
        for (var index = 0; index < input.Length; index++)
        {
            result[index] = Project(input[index]);
        }

        return result;
    }

    public static int[] ProjectWithForeach(int[] input)
    {
        var result = new int[input.Length];
        var index = 0;
        foreach (var value in input)
        {
            result[index++] = Project(value);
        }

        return result;
    }

    public static long SumWithLinq(int[] input) => input.Sum(static value => (long)value);

    public static long SumWithFor(int[] input)
    {
        long sum = 0;
        for (var index = 0; index < input.Length; index++)
        {
            sum += input[index];
        }

        return sum;
    }

    public static long SumWithForeach(int[] input)
    {
        long sum = 0;
        foreach (var value in input)
        {
            sum += value;
        }

        return sum;
    }

    private static bool Keep(int value) => (value & 3) == 0;

    private static int Project(int value) => unchecked(value * 3 + 1);
}
