using CivAssembly.Enums;
using CivAssembly.Models.Units;

namespace CivAssembly.Services.Units;

public interface IUnitFactory
{
    Unit GenerateUnitFromId(UnitId id);
}