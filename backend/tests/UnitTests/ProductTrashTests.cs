using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.UnitTests;

public sealed class ProductTrashTests
{
    private static readonly DateTimeOffset Now = new(2030, 1, 2, 12, 0, 0, TimeSpan.FromHours(2));
    private static Product Product(bool published = true)
    {
        Assert.True(ProductText.TryCreate("name", "details", null, out var text));
        var value = HawalekNow.Domain.Modules.Catalog.Product.Create(Guid.NewGuid(), text!, Guid.NewGuid(), Now);
        value.AddImage(new(Guid.NewGuid().ToString("N"), 2, 2, 8), new(Guid.NewGuid().ToString("N"), 1, 1, 8), Now);
        if (published)
            Assert.True(value.TryPublish(true, new(true, 1, true), Now));
        return value;
    }

    [Fact]
    public void Trash_preserves_content_and_uses_exact30day_deadline_without_extending_duplicate_deletion()
    {
        var value = Product();
        var actor = Guid.NewGuid();
        var image = value.Images.Single();
        Assert.True(value.RequestDelete(actor, Now));
        var generation = value.DeletionGeneration!.Value;
        Assert.Equal(Now.ToUniversalTime(), value.DeletedAt);
        Assert.Equal(Now.ToUniversalTime().AddDays(30), value.PurgeAt);
        Assert.Equal(TimeSpan.Zero, value.DeletedAt!.Value.Offset);
        Assert.Equal(TimeSpan.Zero, value.PurgeAt!.Value.Offset);
        Assert.Equal(actor, value.DeletedBy);
        Assert.Equal(ProductStatus.Published, value.Status);
        Assert.Same(image, value.Images.Single());
        Assert.False(value.RequestDelete(actor, Now.AddDays(1)));
        Assert.Equal(generation, value.DeletionGeneration);
        Assert.True(value.CanRestore(Now.AddDays(30).AddTicks(-1)));
        Assert.False(value.CanRestore(Now.AddDays(30)));
        Assert.False(value.CanPurge(generation, Now.AddDays(30).AddTicks(-1)));
        Assert.True(value.CanPurge(generation, Now.AddDays(30)));
        Assert.False(value.CanPurge(Guid.NewGuid(), Now.AddDays(31)));
        Assert.Equal(Now.ToUniversalTime(), value.LastUpdatedAt);
    }

    [Fact]
    public void Restore_clears_deletion_schedule_and_fences_old_jobs_while_preserving_valid_publication_and_images()
    {
        var value = Product();
        var image = value.Images.Single();
        Assert.True(value.RequestDelete(Guid.NewGuid(), Now));
        var generation = value.DeletionGeneration!.Value;
        value.RecordPurgeSchedule("test-job-42");
        Assert.True(value.Restore(new(true, 1, true), Now.AddDays(1)));
        Assert.Null(value.DeletedAt);
        Assert.Null(value.PurgeAt);
        Assert.Null(value.DeletedBy);
        Assert.Null(value.DeletionGeneration);
        Assert.Null(value.ScheduledPurgeJobId);
        Assert.Equal(ProductStatus.Published, value.Status);
        Assert.Same(image, value.Images.Single());
        Assert.True(image.IsPrimary);
        Assert.False(value.CanPurge(generation, Now.AddDays(60)));
        Assert.Equal(Now.AddDays(1).ToUniversalTime(), value.LastUpdatedAt);
        Assert.False(value.Restore(new(true, 1, true), Now.AddDays(2)));
    }

    [Theory]
    [InlineData(false, 1, true)]
    [InlineData(true, 0, true)]
    [InlineData(true, 1, false)]
    public void Restore_returns_invalid_previously_published_content_to_Draft(bool category, int listings, bool validListings)
    {
        var value = Product();
        Assert.True(value.RequestDelete(Guid.NewGuid(), Now));
        Assert.True(value.Restore(new(category, listings, validListings), Now.AddDays(1)));
        Assert.Equal(ProductStatus.Draft, value.Status);
        Assert.Null(value.DeletedAt);
    }

    [Fact]
    public void Redeletion_has_new_generation_and_full_new_window_and_old_job_cannot_purge_it()
    {
        var value = Product(false);
        var actor = Guid.NewGuid();
        Assert.True(value.RequestDelete(actor, Now));
        var old = value.DeletionGeneration!.Value;
        Assert.True(value.Restore(new(false, 0, false), Now.AddDays(1)));
        Assert.True(value.RequestDelete(actor, Now.AddDays(2)));
        var current = value.DeletionGeneration!.Value;
        Assert.NotEqual(old, current);
        Assert.Equal(Now.AddDays(32), value.PurgeAt);
        Assert.False(value.CanPurge(old, Now.AddDays(32)));
        Assert.False(value.CanPurge(current, Now.AddDays(31)));
        Assert.True(value.CanPurge(current, Now.AddDays(32)));
        Assert.False(value.Restore(new(true, 1, true), Now.AddDays(32)));
        Assert.Equal(current, value.DeletionGeneration);
    }

    [Fact]
    public void Trash_cannot_be_edited_or_published_through_domain_mutations_and_schedule_does_not_fabricate_content_time()
    {
        var value = Product();
        var image = value.Images.Single();
        Assert.Throws<ArgumentException>(() => value.RequestDelete(Guid.Empty, Now));
        Assert.True(value.RequestDelete(Guid.NewGuid(), Now));
        var deletedTime = value.LastUpdatedAt;
        Assert.True(ProductText.TryCreate("edit", "details", null, out var text));
        Assert.Throws<InvalidOperationException>(() => value.Update(text!, value.CategoryId, Now));
        Assert.Throws<InvalidOperationException>(() => value.AddImage(new(Guid.NewGuid().ToString("N"), 1, 1, 8), new(Guid.NewGuid().ToString("N"), 1, 1, 8), Now));
        Assert.False(value.TryPublish(true, new(true, 1, true), Now));
        Assert.False(value.RemoveImage(image.Id, Now));
        Assert.False(value.SelectPrimaryImage(image.Id, Now));
        value.RecordPurgeSchedule("job-1");
        Assert.Equal(deletedTime, value.LastUpdatedAt);
        Assert.Throws<InvalidOperationException>(() => value.RecordPurgeSchedule(" "));
        Assert.Throws<InvalidOperationException>(() => value.RecordPurgeSchedule(new string('x', 101)));
    }
}
