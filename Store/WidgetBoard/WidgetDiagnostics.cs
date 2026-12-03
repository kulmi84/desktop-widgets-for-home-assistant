static class WidgetDiagnostics
{
    static readonly object gate = new();

    internal static void Record(string step, Exception? error = null)
    {
        try
        {
            lock (gate)
            {
                string path = Path.Combine(BoardSelection.Folder, "widget-board-diagnostics.log");
                Directory.CreateDirectory(BoardSelection.Folder);
                if (new FileInfo(path) is { Exists: true, Length: > 65536 })
                    File.WriteAllText(path, "");
                string result = error == null ? "" : $" {error.GetType().Name} 0x{error.HResult:X8}";
                File.AppendAllText(path, $"{DateTime.UtcNow:O} {ReleaseVersion.Build} {step}{result}{Environment.NewLine}");
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
