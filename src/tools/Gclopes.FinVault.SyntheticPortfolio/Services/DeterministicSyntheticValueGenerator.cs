using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace Gclopes.FinVault.SyntheticPortfolio.Services;

internal sealed class DeterministicSyntheticValueGenerator
{
    private readonly byte[] _key;
    private uint _counter;

    public DeterministicSyntheticValueGenerator(string seed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(seed);
        _key = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
    }

    public decimal NextDecimal(
        decimal minimum,
        decimal maximum,
        int decimalPlaces = 2)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minimum, maximum);

        if (decimalPlaces is < 0 or > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        }

        var scale = (decimal)Math.Pow(10, decimalPlaces);
        var minimumValue = checked((int)(minimum * scale));
        var maximumValue = checked((int)(maximum * scale));
        var range = checked((uint)(maximumValue - minimumValue + 1));
        Span<byte> counterBytes = stackalloc byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32LittleEndian(counterBytes, _counter++);
        var digest = HMACSHA256.HashData(_key, counterBytes);
        var offset = BinaryPrimitives.ReadUInt32LittleEndian(digest) % range;

        return (minimumValue + offset) / scale;
    }
}
