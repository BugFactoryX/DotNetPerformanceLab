switch (args)
{
    case ["--first", var operation, var variant, var size, var path]
        when operation is "Serialize" or "Deserialize" && variant is "Reflection" or "Generated" &&
            int.TryParse(size, NumberStyles.None, CultureInfo.InvariantCulture, out var count) &&
            count is >= 0 and <= DataFixture.MaximumRows:
        return JsonProbeRun.FirstUse(operation, variant, count, path);
    case ["--peak", var streamVariant, var file]
        when streamVariant is "Buffered" or "Document" or "Stream" or "AsyncEnumerable" or "Reader":
        return await JsonProbeRun.PeakAsync(streamVariant, file);
    case ["--cpu", var cpuVariant, var cpuFile]
        when cpuVariant is "Buffered" or "Document" or "Stream" or "AsyncEnumerable" or "Reader":
        return await JsonProbeRun.MeasureCpuAsync(cpuVariant, cpuFile);
    default:
        Console.Error.WriteLine("Invalid JSON probe arguments.");
        return 2;
}
