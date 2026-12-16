using System.Text.RegularExpressions;
using HawalekNow.Infrastructure.Shared.Storage;

namespace HawalekNow.IntegrationTests.Fixtures.DatabaseRecovery;

public sealed class RecoveryFileSet : IDisposable
{
    private readonly string parent = Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar);
    private readonly string root;
    public string SourceKeys => Path.Combine(root, "source", "keys");
    public string SourceImages => Path.Combine(root, "source", "images");
    public string RestoredKeys => Path.Combine(root, "restored", "keys");
    public string RestoredImages => Path.Combine(root, "restored", "images");

    public RecoveryFileSet()
    {
        root = Path.GetFullPath(Path.Combine(parent, "HN_P09_Recovery_" + Guid.NewGuid().ToString("N")));
        RequireOwnedPath();
        if (Directory.Exists(root))
            throw new InvalidOperationException("Recovery test directory must be new.");
        Directory.CreateDirectory(root);
        PrivateStoragePermissions.Apply(root, true);
        foreach (var directory in new[] { SourceKeys, SourceImages, RestoredKeys, RestoredImages })
        {
            Directory.CreateDirectory(directory);
            PrivateStoragePermissions.Apply(directory, true);
        }
    }

    public void RestoreFiles()
    {
        RequireOwnedPath();
        CopyPrivateFiles(SourceKeys, RestoredKeys);
        CopyPrivateFiles(SourceImages, RestoredImages);
        Assert.NotEmpty(Directory.GetFiles(RestoredKeys, "key-*.xml"));
        Assert.True(File.Exists(Path.Combine(RestoredImages, ".hawaleknow-owner")));
    }

    private static void CopyPrivateFiles(string source, string destination)
    {
        PrivateStoragePermissions.RejectLinks(source);
        PrivateStoragePermissions.Require(destination, true);
        Assert.Empty(Directory.EnumerateFileSystemEntries(destination));
        foreach (var path in Directory.EnumerateFiles(source, "*", SearchOption.TopDirectoryOnly))
        {
            PrivateStoragePermissions.RejectLinks(path);
            var target = Path.Combine(destination, Path.GetFileName(path));
            File.Copy(path, target, overwrite: false);
            PrivateStoragePermissions.Apply(target, false);
        }
    }

    private void RequireOwnedPath()
    {
        if (Path.GetDirectoryName(root) != parent || !Regex.IsMatch(Path.GetFileName(root), "^HN_P09_Recovery_[a-f0-9]{32}$"))
            throw new InvalidOperationException("Refusing a recovery file operation outside the exact owned temporary directory.");
        PrivateStoragePermissions.RejectLinks(root);
    }

    public void Dispose()
    {
        RequireOwnedPath();
        Directory.Delete(root, recursive: true);
    }
}
