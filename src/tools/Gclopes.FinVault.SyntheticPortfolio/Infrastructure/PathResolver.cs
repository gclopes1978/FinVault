namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure;

internal static class PathResolver
{
    public static string ResolveExistingDirectory(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (Path.IsPathRooted(path))
        {
            var absolutePath = Path.GetFullPath(path);
            return Directory.Exists(absolutePath)
                ? absolutePath
                : throw new DirectoryNotFoundException(
                    "The configured directory does not exist.");
        }

        foreach (var startDirectory in new[]
                 {
                     Directory.GetCurrentDirectory(),
                     AppContext.BaseDirectory
                 })
        {
            foreach (var directory in Ancestors(startDirectory))
            {
                var candidate = Path.GetFullPath(Path.Combine(directory, path));
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        throw new DirectoryNotFoundException(
            "The configured directory does not exist in the current directory or its parents.");
    }

    public static string ResolveRequiredFilePath(string path, string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (Path.IsPathRooted(path))
        {
            var absolutePath = Path.GetFullPath(path);
            return File.Exists(absolutePath)
                ? absolutePath
                : throw new FileNotFoundException(errorMessage, absolutePath);
        }

        foreach (var startDirectory in new[]
                 {
                     Directory.GetCurrentDirectory(),
                     AppContext.BaseDirectory
                 })
        {
            foreach (var directory in Ancestors(startDirectory))
            {
                var candidate = Path.GetFullPath(Path.Combine(directory, path));
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        throw new FileNotFoundException(errorMessage, path);
    }

    private static IEnumerable<string> Ancestors(string directory)
    {
        var current = new DirectoryInfo(directory);
        while (current is not null)
        {
            yield return current.FullName;
            current = current.Parent;
        }
    }
}
