using System.Text;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Shared.Storage;
using ImageMagick;

namespace HawalekNow.IntegrationTests;

public sealed class ProductImageStorageTests
{
    private static string Root() => Path.Combine(Path.GetTempPath(), "HN_ProductImageTest_" + Guid.NewGuid().ToString("N"), "images");
    private static string Key() => Guid.CreateVersion7().ToString("N");
    [Theory]
    [InlineData(4000, 2000, 1600, 800, 320, 160)]
    [InlineData(2000, 4000, 800, 1600, 160, 320)]
    [InlineData(4096, 4096, 1600, 1600, 320, 320)]
    [InlineData(2, 3, 2, 3, 2, 3)]
    public async Task Actual_product_decode_resizes_without_upscaling_and_persists_both_private_variants(int width, int height, int displayWidth, int displayHeight, int thumbnailWidth, int thumbnailHeight)
    {
        var root = Root();
        var display = Key();
        var thumbnail = Key();
        var clock = new ManualTimeProvider(TimeProvider.System.GetUtcNow());
        var storage = new LocalFileStorage(root, clock);
        var saved = await storage.WriteProductImagesAsync(display, thumbnail, new MemoryStream(StorageTestImages.Png(width, height, "private-gps-marker")), default);
        Assert.Equal((displayWidth, displayHeight), (saved.Display.Width, saved.Display.Height));
        Assert.Equal((thumbnailWidth, thumbnailHeight), (saved.Thumbnail.Width, saved.Thumbnail.Height));
        Assert.Equal(clock.GetUtcNow(), saved.Display.CreatedAt);
        var reopened = new LocalFileStorage(root, clock);
        foreach (var item in new[]
        {
            saved.Display,
            saved.Thumbnail
        }

        )
        {
            var bytes = await reopened.ReadImageAsync(item.Key, default);
            Assert.NotNull(bytes);
            Assert.Equal(item.Length, bytes.LongLength);
            using var decoded = new MagickImage(bytes);
            Assert.Equal(MagickFormat.Png, decoded.Format);
            Assert.Equal((uint)item.Width, decoded.Width);
            Assert.Equal((uint)item.Height, decoded.Height);
            Assert.DoesNotContain("private-gps-marker", Encoding.UTF8.GetString(bytes));
            PrivateStoragePermissions.Require(Path.Combine(root, item.Key + ".png"), false);
        }

        PrivateStoragePermissions.Require(root, true);
        Assert.Equal(2, Directory.EnumerateFiles(root, "*.png").Count());
        Assert.Equal(2, Directory.EnumerateFiles(root, "*.json").Count());
    }

    [Fact]
    public async Task JPEG_orientation_is_applied_and_EXIF_GPS_artist_and_comment_are_removed_from_both_variants()
    {
        using var input = new MagickImage(StorageTestImages.Png(80, 40));
        var profile = new ExifProfile();
        profile.SetValue(ExifTag.Orientation, (ushort)6);
        profile.SetValue(ExifTag.GPSLatitude, new Rational[] { new(30), new(2), new(3) });
        profile.SetValue(ExifTag.GPSLatitudeRef, "N");
        profile.SetValue(ExifTag.GPSLongitude, new Rational[] { new(31), new(4), new(5) });
        profile.SetValue(ExifTag.GPSLongitudeRef, "E");
        profile.SetValue(ExifTag.Artist, "private-artist-location");
        input.SetProfile(profile);
        input.Orientation = Orientation.RightTop;
        input.Comment = "private-comment-location";
        var bytes = input.ToByteArray(MagickFormat.Jpeg);
        Assert.Contains("private-artist-location", Encoding.UTF8.GetString(bytes));
        using (var source = new MagickImage(bytes))
            Assert.Equal(Orientation.RightTop, source.Orientation);
        var root = Root();
        var storage = new LocalFileStorage(root, TimeProvider.System);
        var saved = await storage.WriteProductImagesAsync(Key(), Key(), new MemoryStream(bytes), default);
        Assert.Equal((40, 80), (saved.Display.Width, saved.Display.Height));
        foreach (var image in new[]
        {
            saved.Display,
            saved.Thumbnail
        }

        )
        {
            var normalized = await storage.ReadImageAsync(image.Key, default);
            Assert.NotNull(normalized);
            using var decoded = new MagickImage(normalized);
            Assert.Null(decoded.GetExifProfile());
            Assert.Null(decoded.GetXmpProfile());
            Assert.DoesNotContain("private-artist-location", Encoding.UTF8.GetString(normalized));
            Assert.DoesNotContain("private-comment-location", Encoding.UTF8.GetString(normalized));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public async Task Fake_corrupt_active_animated_oversized_and_trailing_PNG_content_cannot_write_a_variant(int variant)
    {
        var bytes = variant switch
        {
            0 => Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg'><script>bad</script></svg>"),
            1 => new byte[]
            {
                255,
                216,
                255,
                0
            },
            2 => StorageTestImages.Png()[..30],
            3 => StorageTestImages.Png().Concat(Encoding.ASCII.GetBytes("<script>tail</script>")).ToArray(),
            4 => StorageTestImages.Png(animated: true),
            5 => StorageTestImages.Png(4097, 1),
            6 => new byte[ImageStorageLimits.ProductMaxInputBytes + 1],
            _ => Encoding.ASCII.GetBytes("GIF89a-not-permitted")
        };
        var root = Root();
        var storage = new LocalFileStorage(root, TimeProvider.System);
        await Assert.ThrowsAsync<InvalidImageException>(() => storage.WriteProductImagesAsync(Key(), Key(), new MemoryStream(bytes), default));
        Assert.Empty(Directory.EnumerateFiles(root, "*.png"));
        Assert.Empty(Directory.EnumerateFiles(root, "*.json"));
    }

    [Fact]
    public async Task Product_input_larger_than_logo_limit_is_accepted_without_widening_logo_input_or_dimensions()
    {
        var bytes = StorageTestImages.Png(1600, 1600, noise: true);
        Assert.True(bytes.Length > ImageStorageLimits.MaxInputBytes);
        Assert.True(bytes.Length < ImageStorageLimits.ProductMaxInputBytes);
        var storage = new LocalFileStorage(Root(), TimeProvider.System);
        await Assert.ThrowsAsync<InvalidImageException>(() => storage.WriteImageAsync(Key(), new MemoryStream(bytes), default));
        var product = await storage.WriteProductImagesAsync(Key(), Key(), new MemoryStream(bytes), default);
        Assert.Equal(1600, product.Display.Width);
        Assert.Equal(320, product.Thumbnail.Width);
        await Assert.ThrowsAsync<InvalidImageException>(() => storage.WriteImageAsync(Key(), new MemoryStream(StorageTestImages.Png(2049, 1)), default));
        Assert.Equal(2, (await storage.WriteImageAsync(Key(), new MemoryStream(StorageTestImages.Png(2, 2)), default)).Width);
    }

    [Theory]
    [InlineData("../escape")]
    [InlineData("C:\\outside.png")]
    [InlineData("https://example.invalid/image")]
    [InlineData("0123456789012345678901234567890A")]
    public async Task Both_product_variant_keys_are_generated_private_keys_and_paths_are_rejected_before_filesystem_use(string invalid)
    {
        var root = Root();
        var storage = new LocalFileStorage(root, TimeProvider.System);
        var bytes = StorageTestImages.Png();
        await Assert.ThrowsAsync<InvalidImageException>(() => storage.WriteProductImagesAsync(invalid, Key(), new MemoryStream(bytes), default));
        await Assert.ThrowsAsync<InvalidImageException>(() => storage.WriteProductImagesAsync(Key(), invalid, new MemoryStream(bytes), default));
        var key = Key();
        await Assert.ThrowsAsync<InvalidImageException>(() => storage.WriteProductImagesAsync(key, key, new MemoryStream(bytes), default));
        Assert.False(Directory.Exists(root));
    }

    [Fact]
    public async Task Partial_pair_failure_keeps_existing_owned_image_and_exposes_new_candidate_for_caller_compensation()
    {
        var root = Root();
        var display = Key();
        var thumbnail = Key();
        var storage = new LocalFileStorage(root, TimeProvider.System);
        await storage.WriteImageAsync(thumbnail, new MemoryStream(StorageTestImages.Png(2, 3)), default);
        var old = await storage.ReadImageAsync(thumbnail, default);
        await Assert.ThrowsAsync<StorageIntegrityException>(() => storage.WriteProductImagesAsync(display, thumbnail, new MemoryStream(StorageTestImages.Png(8, 4)), default));
        Assert.Equal(old, await storage.ReadImageAsync(thumbnail, default));
        Assert.NotNull(await storage.ReadImageAsync(display, default));
        await storage.DeleteOwnedAsync(display, default);
        Assert.Null(await storage.ReadImageAsync(display, default));
        Assert.Equal(old, await storage.ReadImageAsync(thumbnail, default));
    }
}
