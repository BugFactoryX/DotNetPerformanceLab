namespace DotNetPerformanceLab.Workloads.Serialization;

public readonly record struct DataSummary(int Count, long IdSum, long ValueSum, long LabelCharacters, int NullLabels)
{
    public DataSummary Add(DataRow row) =>
        new(Count + 1, IdSum + row.Id, ValueSum + row.Value, LabelCharacters + (row.Label?.Length ?? 0),
            NullLabels + (row.Label is null ? 1 : 0));

    public static DataSummary FromRows(DataRow[] rows)
    {
        var result = new DataSummary();
        foreach (var row in rows)
        {
            result = result.Add(row ?? throw new JsonException("Each array element must be an object."));
        }

        return result;
    }
}
