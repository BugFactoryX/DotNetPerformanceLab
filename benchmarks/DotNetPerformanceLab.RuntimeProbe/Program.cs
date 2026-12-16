if (args is [var command, var value, ..] &&
    int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var size) &&
    size is > 0 and <= 32771)
{
    switch (args)
    {
        case ["--first-use", _]:
            ProbeRun.FirstUse(size);
            return 0;
        case ["--deployment", _]:
            return ProbeRun.Deployment(size);
        case ["--diagnose", _, var diagnostic] when diagnostic is "tiered" or "monomorphic" or "polymorphic" or "dispatch":
            ProbeRun.Diagnose(size, diagnostic);
            return 0;
        case ["--simd", _, var variant] when variant is "Scalar" or "NumericsVector" or "Intrinsic128" or "Intrinsic256":
            return ProbeRun.SimdCpu(size, variant);
    }
}

Console.Error.WriteLine("Invalid runtime probe arguments.");
return 2;
