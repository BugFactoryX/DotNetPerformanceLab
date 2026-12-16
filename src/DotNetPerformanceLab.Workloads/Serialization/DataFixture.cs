namespace DotNetPerformanceLab.Workloads.Serialization;

public static class DataFixture
{
    public const int MaximumRows = 8192;

    public static object Create(DataShape shape) => shape switch
    {
        DataShape.Dto => CreateRows(2)[1],
        DataShape.Nested => CreateSnapshot(64, 4),
        DataShape.LargeGraph => CreateSnapshot(MaximumRows, 32),
        _ => throw new ArgumentOutOfRangeException(nameof(shape))
    };

    public static DataRow[] CreateRows(int count, bool unicode = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaximumRows);
        var rows = new DataRow[count];
        for (var index = 0; index < count; index++)
        {
            rows[index] = new DataRow
            {
                Id = index + 1,
                Label = CreateLabel(index, unicode),
                Value = index * 7919 % 100_000 - 50_000
            };
        }

        return rows;
    }

    public static DataSnapshot CreateSnapshot(int count, int groupCount = 4, bool unicode = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(groupCount, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(groupCount, 32);
        var rows = CreateRows(count, unicode);
        var groups = new DataGroup[groupCount];
        for (var index = 0; index < groupCount; index++)
        {
            var start = index * count / groupCount;
            var end = (index + 1) * count / groupCount;
            groups[index] = new DataGroup
            {
                Name = FormattableString.Invariant($"group-{index:D2}"),
                Items = rows[start..end]
            };
        }

        return new DataSnapshot { Name = "synthetic-snapshot", Groups = groups };
    }

    private static string? CreateLabel(int index, bool unicode)
    {
        if (index % 7 == 0)
        {
            return null;
        }

        if (index % 11 == 0)
        {
            return string.Empty;
        }

        return unicode
            ? FormattableString.Invariant($"árvíz 東京 {index:D5}")
            : FormattableString.Invariant($"item-{index:D5}");
    }
}
