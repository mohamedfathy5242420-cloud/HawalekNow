using System.Text.RegularExpressions;
using HawalekNow.Infrastructure.Shared.Storage;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public sealed class PerformanceFiles : IDisposable
{
    private readonly string parent = Path.GetFullPath(Path.GetTempPath());
    private readonly string root;
    public string Images => Path.Combine(root, "images");

    public PerformanceFiles()
    {
        root = Path.Combine(parent, "HN_P09_Performance_" + Guid.NewGuid().ToString("N"));
        RequireOwned();
        Directory.CreateDirectory(root);
        PrivateStoragePermissions.Apply(root, true);
        Directory.CreateDirectory(Images);
        PrivateStoragePermissions.Apply(Images, true);
    }

    private void RequireOwned()
    {
        if (Path.GetDirectoryName(root) != parent.TrimEnd(Path.DirectorySeparatorChar) ||
            !Regex.IsMatch(Path.GetFileName(root), "^HN_P09_Performance_[a-f0-9]{32}$"))
            throw new InvalidOperationException("Refusing an unowned performance directory.");
        PrivateStoragePermissions.RejectLinks(root);
    }

    public void Dispose()
    {
        RequireOwned();
        Directory.Delete(root, recursive: true);
    }
}
