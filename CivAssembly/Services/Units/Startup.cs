using System.Buffers.Binary;
using System.Text;
using CivAssembly.Enums;
using CivAssembly.Models.Units;

namespace CivAssembly.Services.Units;

public static class Startup
{
    private const long UnitTableOffset = 0x2DA4A;
    private const int UnitCount = 28;
    private const int UnitEntryBytes = 34;

    public static IServiceCollection AddUnitServices(this IServiceCollection services)
    {
        // read binaries
        FileStream stream = File.OpenRead("../binaries/CIV_UNP.EXE");
        stream.Seek(UnitTableOffset, SeekOrigin.Begin);

        Dictionary<UnitId, Unit> units = [];
        
        byte[] unitBuffer = new byte[UnitEntryBytes];
        for (int i = 0; i < UnitCount; i++)
        {
            stream.ReadExactly(unitBuffer);
            Unit unit = ParseUnit(unitBuffer);
            units[(UnitId)i] = unit;
        }

        UnitFactory unitFactory = new(units);

        services.AddSingleton<IUnitFactory>(unitFactory);

        return services;
    }

    private const int UnitNameByteMaxSize = 12;

    private static Unit ParseUnit(ReadOnlySpan<byte> entry)
    {
        ReadOnlySpan<byte> nameSpan = entry[..UnitNameByteMaxSize];
        int zeroIndex = nameSpan.IndexOf((byte)0);
        if (zeroIndex >= 0)
            nameSpan = nameSpan[..zeroIndex];

        string name = Encoding.ASCII.GetString(nameSpan);

        int offset = UnitNameByteMaxSize;

        ushort obsoleteTechId  = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort domain          = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort movementRate    = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort fuel            = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort attack          = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort defense         = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort cost            = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort visibility      = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort transportSlots  = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort aiRole          = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2)); offset += 2;
        ushort requiredTechId  = BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(offset, 2));

        return new()
        {
            Name = name,
            ObsoleteTechId = obsoleteTechId == 0x7F ? -1 : obsoleteTechId,
            Domain = (UnitDomain)domain,
            MovementRate = movementRate,
            Fuel = (Fuel)fuel,
            Attack = attack,
            Defense = defense,
            Cost = cost,
            Visibility = visibility,
            TransportSlots = transportSlots,
            AiRole = (AiRole)aiRole,
            RequiredTechId = requiredTechId == 0xFFFF ? -1 : requiredTechId
        };
    }
}