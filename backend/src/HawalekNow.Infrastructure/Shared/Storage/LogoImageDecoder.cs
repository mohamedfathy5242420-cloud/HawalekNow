using HawalekNow.Application.Shared.Storage;
using ImageMagick;
using ImageMagick.Configuration;

namespace HawalekNow.Infrastructure.Shared.Storage;

public static class LogoImageDecoder
{
    private static readonly Lazy<bool> Initialized = new(Initialize);
    private static readonly SemaphoreSlim DecodeLock = new(1, 1);
    private static bool Initialize()
    {
        // Process-wide policy is installed before the first native decoder call.
        var directory = Path.Combine(Path.GetTempPath(), "HN_ImagePolicy_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        PrivateStoragePermissions.Apply(directory, true);
        var files = ConfigurationFiles.Default;
        files.Policy.Data = """
            <policymap>
              <policy domain="delegate" rights="none" pattern="*" />
              <policy domain="filter" rights="none" pattern="*" />
              <policy domain="coder" rights="none" pattern="*" />
              <policy domain="coder" rights="read|write" pattern="{JPEG,PNG}" />
              <policy domain="path" rights="none" pattern="@*" />
            </policymap>
            """;
        MagickNET.Initialize(files, directory);
        foreach (var file in Directory.EnumerateFiles(directory))
            PrivateStoragePermissions.Apply(file, false);
        // Common hard ceiling; each profile is checked by a metadata-only ping BEFORE pixel decoding.
        ResourceLimits.Width = ImageStorageLimits.ProductMaxDimension;
        ResourceLimits.Height = ImageStorageLimits.ProductMaxDimension;
        // ImageMagick needs cache bookkeeping headroom at an exact-area boundary (Disk remains0).
        // The ping and decoded dimensions still enforce the strict4096 input ceiling.
        ResourceLimits.Area = (ImageStorageLimits.ProductMaxDimension + 1) * (ImageStorageLimits.ProductMaxDimension + 1);
        ResourceLimits.Memory = 128 * 1024 * 1024;
        ResourceLimits.MaxMemoryRequest = 128 * 1024 * 1024;
        // Native pixel-cache checks require a limit above the one-image list length.
        // Count is still explicitly one; APNG is rejected before decoding.
        ResourceLimits.MaxProfileSize = 1024 * 1024;
        ResourceLimits.Disk = 0;
        ResourceLimits.ListLength = 2;
        ResourceLimits.Thread = 1;
        return true;
    }

    public static async Task<(byte[] Bytes, int Width, int Height)> DecodeAsync(Stream input, CancellationToken cancellationToken)
    {
        var decoded = await DecodeCoreAsync(input, false, cancellationToken);
        return decoded.Display;
    }

    public static Task<((byte[] Bytes, int Width, int Height) Display, (byte[] Bytes, int Width, int Height) Thumbnail)> DecodeProductAsync(Stream input, CancellationToken cancellationToken) => DecodeCoreAsync(input, true, cancellationToken);
    private static async Task<((byte[] Bytes, int Width, int Height) Display, (byte[] Bytes, int Width, int Height) Thumbnail)> DecodeCoreAsync(Stream input, bool product, CancellationToken cancellationToken)
    {
        // Serialize input buffering as well as native work, so queued calls do not each allocate8MiB.
        await DecodeLock.WaitAsync(cancellationToken);
        var nativeReady = false;
        try
        {
            _ = Initialized.Value;
            nativeReady = true;
            var maximumInput = product ? ImageStorageLimits.ProductMaxInputBytes : ImageStorageLimits.MaxInputBytes;
            var maximumDimension = product ? ImageStorageLimits.ProductMaxDimension : ImageStorageLimits.MaxDimension;
            ResourceLimits.Memory = product ? 128UL * 1024 * 1024 : 64UL * 1024 * 1024;
            ResourceLimits.MaxMemoryRequest = ResourceLimits.Memory;
            var bytes = await ReadBoundedAsync(input, maximumInput, cancellationToken);
            var format = Format(bytes);
            var settings = new MagickReadSettings
            {
                Format = format
            };
            var info = new MagickImageInfo(bytes, settings);
            if (info.Width == 0 || info.Height == 0 || info.Width > maximumDimension || info.Height > maximumDimension)
                throw new InvalidImageException();
            using var images = new MagickImageCollection(bytes, settings);
            if (images.Count != 1)
                throw new InvalidImageException();
            var image = images[0];
            if (image.Width == 0 || image.Height == 0 || image.Width > maximumDimension || image.Height > maximumDimension)
                throw new InvalidImageException();
            image.AutoOrient();
            image.Strip();
            image.Depth = 8;
            image.ColorSpace = ColorSpace.sRGB;
            if (product)
                Shrink(image, ImageStorageLimits.ProductDisplayDimension);
            var display = Encode(image);
            if (!product)
                return (display, default);
            Shrink(image, ImageStorageLimits.ProductThumbnailDimension);
            return (display, Encode(image));
        }
        catch (MagickException)
        {
            throw new InvalidImageException();
        }
        finally
        {
            // Keep the process baseline usable by other trusted native image operations between calls.
            try
            {
                if (nativeReady)
                {
                    ResourceLimits.Memory = 128 * 1024 * 1024;
                    ResourceLimits.MaxMemoryRequest = 128 * 1024 * 1024;
                }
            }
            finally
            {
                DecodeLock.Release();
            }
        }
    }

    private static async Task<byte[]> ReadBoundedAsync(Stream input, int maximumInput, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[16384];
        while (true)
        {
            var count = await input.ReadAsync(chunk, cancellationToken);
            if (count == 0)
                break;
            if (buffer.Length + count > maximumInput)
                throw new InvalidImageException();
            buffer.Write(chunk, 0, count);
        }

        return buffer.ToArray();
    }

    private static MagickFormat Format(byte[] bytes)
    {
        var format = bytes.AsSpan().StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) ? MagickFormat.Png : bytes.AsSpan().StartsWith(new byte[] { 255, 216, 255 }) ? MagickFormat.Jpeg : throw new InvalidImageException();
        if (format == MagickFormat.Png && !SinglePng(bytes))
            throw new InvalidImageException();
        return format;
    }

    private static void Shrink(IMagickImage<byte> image, int maximum)
    {
        if (image.Width > maximum || image.Height > maximum)
            image.Resize((uint)maximum, (uint)maximum);
    }

    private static (byte[] Bytes, int Width, int Height) Encode(IMagickImage<byte> image)
    {
        var bytes = image.ToByteArray(MagickFormat.Png);
        if (bytes.Length > ImageStorageLimits.MaxStoredBytes)
            throw new InvalidImageException();
        return (bytes, checked((int)image.Width), checked((int)image.Height));
    }

    private static bool SinglePng(byte[] bytes)
    {
        var offset = 8;
        while (offset <= bytes.Length - 12)
        {
            var length = System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset, 4));
            if (length > int.MaxValue || length > bytes.Length - offset - 12)
                return false;
            var type = bytes.AsSpan(offset + 4, 4);
            if (type.SequenceEqual("acTL"u8) || type.SequenceEqual("fcTL"u8) || type.SequenceEqual("fdAT"u8))
                return false;
            offset += checked((int)length + 12);
            if (type.SequenceEqual("IEND"u8))
                return offset == bytes.Length;
        }

        return false;
    }
}
