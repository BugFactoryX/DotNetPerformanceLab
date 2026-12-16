namespace DotNetPerformanceLab.Workloads.GarbageCollection;

public static class AllocationLifetimeWorkload
{
    public const int RetainedSlots = 64;
    public const int MaxAllocations = 4096;

    public static AllocationCell[] CreateSlots(int slots)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(slots, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(slots, RetainedSlots);
        var cells = new AllocationCell[slots];
        for (var index = 0; index < cells.Length; index++)
        {
            cells[index] = new AllocationCell(0);
        }

        return cells;
    }

    public static long Allocate(int count, AllocationCell[] roots)
    {
        Validate(count, roots);
        long total = 0;
        var slot = 0;
        for (var index = 0; index < count; index++)
        {
            var cell = new AllocationCell(index + 1);
            roots[slot] = cell;
            total += cell.Value;
            if (++slot == roots.Length)
            {
                slot = 0;
            }
        }

        return total;
    }

    public static long Reuse(int count, AllocationCell[] roots)
    {
        Validate(count, roots);
        long total = 0;
        var slot = 0;
        for (var index = 0; index < count; index++)
        {
            var cell = roots[slot];
            cell.Value = index + 1;
            total += cell.Value;
            if (++slot == roots.Length)
            {
                slot = 0;
            }
        }

        return total;
    }

    private static void Validate(int count, AllocationCell[] roots)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaxAllocations);
        ArgumentOutOfRangeException.ThrowIfLessThan(roots.Length, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(roots.Length, RetainedSlots);
    }
}
