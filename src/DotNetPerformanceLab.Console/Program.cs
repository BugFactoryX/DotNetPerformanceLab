var terminal = args.Length == 0 && !SystemConsole.IsInputRedirected && !SystemConsole.IsOutputRedirected
    ? AnsiConsole.Create(ConsoleApplication.CreateTerminalSettings())
    : null;

using var cancellation = new CancellationTokenSource();
SystemConsole.CancelKeyPress += (_, signal) =>
{
    signal.Cancel = true;
    cancellation.Cancel();
};

return (int)await ConsoleApplication.RunAsync(args, BenchmarkCatalog.Default, SystemConsole.Out, SystemConsole.Error,
    terminal, cancellation.Token);
