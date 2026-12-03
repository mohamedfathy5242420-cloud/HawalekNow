namespace HawalekNow.Application.Shared.Storage;

// Each owning module checks all of its committed references, including non-public content and trash.
// Called under the same SQL transaction/file-key lock used by mutations that attach that key.
public interface IStoredImageReferences
{
    Task<bool> ContainsAsync(string key, CancellationToken cancellationToken);
}
