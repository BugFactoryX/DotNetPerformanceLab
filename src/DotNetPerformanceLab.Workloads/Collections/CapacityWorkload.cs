namespace DotNetPerformanceLab.Workloads.Collections;

public static class CapacityWorkload
{
    public static List<int> BuildList(int[] input, bool presize)
    {
        var result = presize ? new List<int>(input.Length) : new List<int>();
        foreach (var value in input)
        {
            result.Add(value);
        }

        return result;
    }

    public static Dictionary<int, int> BuildDictionary(int[] input, bool presize)
    {
        var result = presize ? new Dictionary<int, int>(input.Length) : new Dictionary<int, int>();
        for (var index = 0; index < input.Length; index++)
        {
            result.Add(index, input[index]);
        }

        return result;
    }
}
