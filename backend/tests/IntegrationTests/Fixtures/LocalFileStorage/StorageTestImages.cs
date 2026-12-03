using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Shared.Storage;

namespace HawalekNow.IntegrationTests;

public static class StorageTestImages
{
    // Independent minimal PNG fixture, using the documented PNG chunk format and BCL compression.
    public static byte[] Png(int width = 1, int height = 1, string? text = null, bool animated = false, bool noise = false)
    {
        using var output = new MemoryStream();
        output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0, 4), width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4, 4), height);
        header[8] = 8;
        header[9] = 2;
        Chunk(output, "IHDR", header);
        if (text is not null)
            Chunk(output, "tEXt", Encoding.ASCII.GetBytes("Comment\0" + text));
        if (animated)
            Chunk(output, "acTL", new byte[] { 0, 0, 0, 1, 0, 0, 0, 0 });
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Fastest, true))
            for (var row = 0; row < height; row++)
            {
                var pixels = new byte[checked(width * 3)];
                if (noise)
                    System.Security.Cryptography.RandomNumberGenerator.Fill(pixels);
                zlib.WriteByte(0);
                zlib.Write(pixels);
            }

        Chunk(output, "IDAT", compressed.ToArray());
        Chunk(output, "IEND", []);
        return output.ToArray();
    }

    private static void Chunk(Stream target, string name, byte[] data)
    {
        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, data.Length);
        target.Write(header);
        var type = Encoding.ASCII.GetBytes(name);
        target.Write(type);
        target.Write(data);
        uint crc = uint.MaxValue;
        foreach (var value in type.Concat(data))
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? 0xedb88320U ^ (crc >> 1) : crc >> 1;
        }

        BinaryPrimitives.WriteUInt32BigEndian(header, crc ^ uint.MaxValue);
        target.Write(header);
    }
}
