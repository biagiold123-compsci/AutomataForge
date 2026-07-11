using System.Collections;
using System.Text.Json;
using AutomataForge.Core.Rules;

namespace AutomataForge.Core.Persistence;

/// <summary>
/// Reads and writes ".afrg" save files: a small magic header, JSON metadata (rule name,
/// dimensions, generation), then the grid itself bit-packed 3 bits/cell via <see cref="BitArray"/>
/// (CellState currently needs 3 bits: 6 defined values, room for 8).
/// </summary>
public static class SimulationSerializer
{
    private const uint MagicNumber = 0x41465247; // "AFRG"
    private const byte FormatVersion = 1;
    private const int BitsPerCell = 3;

    public static void Save(string path, SimulationEngine engine)
    {
        var metadata = new SimulationSnapshot
        {
            RuleName = engine.Rule.Name,
            Width = engine.Width,
            Height = engine.Height,
            Generation = engine.Generation,
            SavedAtUtc = DateTimeOffset.UtcNow,
        };

        byte[] metadataJson = JsonSerializer.SerializeToUtf8Bytes(metadata);

        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);

        writer.Write(MagicNumber);
        writer.Write(FormatVersion);
        writer.Write(metadataJson.Length);
        writer.Write(metadataJson);

        var bits = new BitArray(engine.Width * engine.Height * BitsPerCell);
        int bitIndex = 0;
        foreach (var (_, _, value) in engine.CurrentGrid.Enumerate())
        {
            byte b = (byte)value;
            for (int i = 0; i < BitsPerCell; i++)
            {
                bits[bitIndex++] = (b & (1 << i)) != 0;
            }
        }

        var packed = new byte[(bits.Length + 7) / 8];
        bits.CopyTo(packed, 0);

        writer.Write(packed.Length);
        writer.Write(packed);
    }

    public static SimulationEngine Load(string path, IReadOnlyDictionary<string, ICellularAutomatonRule> ruleCatalog)
    {
        using var stream = File.OpenRead(path);
        using var reader = new BinaryReader(stream);

        uint magic = reader.ReadUInt32();
        if (magic != MagicNumber)
            throw new InvalidDataException("Not a valid Automata Forge save file.");

        byte version = reader.ReadByte();
        if (version != FormatVersion)
            throw new InvalidDataException($"Unsupported save format version {version}.");

        int metadataLength = reader.ReadInt32();
        byte[] metadataJson = reader.ReadBytes(metadataLength);
        var metadata = JsonSerializer.Deserialize<SimulationSnapshot>(metadataJson)
            ?? throw new InvalidDataException("Save file metadata is corrupt.");

        if (!ruleCatalog.TryGetValue(metadata.RuleName, out var rule))
            throw new InvalidDataException($"Unknown rule '{metadata.RuleName}' referenced by save file.");

        int packedLength = reader.ReadInt32();
        byte[] packed = reader.ReadBytes(packedLength);
        var bits = new BitArray(packed);

        var engine = new SimulationEngine(metadata.Width, metadata.Height, rule);

        int bitIndex = 0;
        for (int y = 0; y < metadata.Height; y++)
        {
            for (int x = 0; x < metadata.Width; x++)
            {
                byte b = 0;
                for (int i = 0; i < BitsPerCell; i++)
                {
                    if (bits[bitIndex++]) b |= (byte)(1 << i);
                }
                engine[x, y] = (CellState)b;
            }
        }

        engine.RestoreGeneration(metadata.Generation);
        return engine;
    }
}
