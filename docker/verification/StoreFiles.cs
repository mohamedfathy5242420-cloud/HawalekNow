using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HawalekNow.Infrastructure.Shared.Storage;

// Standalone runtime verifier: no Program host, SQL, Identity account or application database.
if (args.Length != 4 || args[0] is not ("write" or "read")) throw new InvalidOperationException("Expected an isolated storage verification command.");
var mode = args[0]; var root = args[1]; var key = args[2]; var receiptPath = args[3];
var files = new LocalFileStorage(root, TimeProvider.System);
if (mode == "write")
{
    var logo = await files.WriteImageAsync(key, new MemoryStream(Png(1, 1)), default);
    var product = await files.WriteProductImagesAsync(VariantKey(key, "display"), VariantKey(key, "thumbnail"), new MemoryStream(Png(2000, 1000)), default);
    if (product.Display.Width != 1600 || product.Display.Height != 800 || product.Thumbnail.Width != 320 || product.Thumbnail.Height != 160)
        throw new InvalidOperationException("Product variants have unexpected dimensions.");
    var entries = new List<FileReceipt>();
    foreach (var image in new[] { logo, product.Display, product.Thumbnail })
    {
        var bytes = await files.ReadImageAsync(image.Key, default) ?? throw new InvalidOperationException("Written image unavailable.");
        entries.Add(new(image.Key, Convert.ToHexString(SHA256.HashData(bytes)), image.Length, image.Width, image.Height));
    }
    await File.WriteAllTextAsync(receiptPath, JsonSerializer.Serialize(new Receipt(entries.ToArray())));
    PrivateStoragePermissions.Apply(receiptPath, false);
}
else
{
    var expected = JsonSerializer.Deserialize<Receipt>(await File.ReadAllTextAsync(receiptPath)) ?? throw new InvalidOperationException("Missing verification receipt.");
    if (expected.Images.Length != 3 || expected.Images.Select(value => value.Key).Distinct().Count() != 3 ||
        expected.Images[0].Key != key || expected.Images[1].Key != VariantKey(key, "display") || expected.Images[2].Key != VariantKey(key, "thumbnail"))
        throw new InvalidOperationException("Expected the logo and both product variants.");
    foreach (var image in expected.Images)
    {
        var bytes = await files.ReadImageAsync(image.Key, default) ?? throw new InvalidOperationException("Image did not survive restart.");
        var info = new ImageMagick.MagickImageInfo(bytes);
        if (image.Length != bytes.LongLength || image.Sha256 != Convert.ToHexString(SHA256.HashData(bytes)) || image.Width != info.Width || image.Height != info.Height)
            throw new InvalidOperationException("Restart changed an image or its dimensions.");
    }
    PrivateStoragePermissions.Require(root, true);
    foreach (var path in Directory.EnumerateFiles(root)) PrivateStoragePermissions.Require(path, false);
}
Console.WriteLine("PASS: isolated logo and two product variants " + mode + "; private permissions, dimensions and normalized PNG verified.");

static string VariantKey(string seed, string variant) => Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(seed + ":" + variant)))[..32].ToLowerInvariant();
static byte[] Png(int width, int height)
{
    using var output = new MemoryStream(); output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
    var header = new byte[13]; BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0, 4), width); BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4, 4), height); header[8] = 8; header[9] = 2;
    Chunk(output, "IHDR", header);
    using var compressed = new MemoryStream();
    using (var zlib = new ZLibStream(compressed, CompressionLevel.Fastest, true))
        for (var row = 0; row < height; row++) { zlib.WriteByte(0); zlib.Write(new byte[checked(width * 3)]); }
    Chunk(output, "IDAT", compressed.ToArray()); Chunk(output, "IEND", []); return output.ToArray();
}
static void Chunk(Stream target, string name, byte[] data)
{
    var header = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(header, data.Length); target.Write(header);
    var type = Encoding.ASCII.GetBytes(name); target.Write(type); target.Write(data); uint crc = uint.MaxValue;
    foreach (var value in type.Concat(data)) { crc ^= value; for (var bit = 0; bit < 8; bit++) crc = (crc & 1) != 0 ? 0xedb88320U ^ (crc >> 1) : crc >> 1; }
    BinaryPrimitives.WriteUInt32BigEndian(header, crc ^ uint.MaxValue); target.Write(header);
}
sealed record FileReceipt(string Key, string Sha256, long Length, int Width, int Height);
sealed record Receipt(FileReceipt[] Images);
