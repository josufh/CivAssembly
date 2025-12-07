using CivAssembly.Enums;
using CivAssembly.Models.Units;

namespace CivAssembly.Services.Units;

public sealed class UnitFactory(Dictionary<UnitId, Unit> units) : IUnitFactory
{
    private readonly Dictionary<UnitId, Unit> _units = units;

    public Unit GenerateUnitFromId(UnitId id)
    {
        return _units[id];
    }
}