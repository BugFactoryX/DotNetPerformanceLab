using var cancellation = new CancellationTokenSource();
SystemConsole.CancelKeyPress += (_, signal) =>
{
    signal.Cancel = true;
    cancellation.Cancel();
};

using var redirectedOutput = SystemConsole.IsOutputRedirected ? OpenUtf8Writer(SystemConsole.OpenStandardOutput()) : null;
using var redirectedError = SystemConsole.IsErrorRedirected ? OpenUtf8Writer(SystemConsole.OpenStandardError()) : null;
return (int)await CliApplication.RunAsync(args, BenchmarkCatalog.Default, redirectedOutput ?? SystemConsole.Out,
    redirectedError ?? SystemConsole.Error, cancellation.Token);

static StreamWriter OpenUtf8Writer(Stream stream) =>
    new(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true };
