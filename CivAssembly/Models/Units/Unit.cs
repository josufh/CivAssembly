using CivAssembly.Enums;

namespace CivAssembly.Models.Units;

public sealed class Unit
{
    public string Name { get; init; } = string.Empty;
    public int ObsoleteTechId { get; init; }
    public UnitDomain Domain { get; init; }
    public int MovementRate { get; init; }
    public Fuel Fuel { get; init; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Cost { get; init; }
    public int Visibility { get; init; }
    public int TransportSlots { get; init; }
    public AiRole AiRole { get; init; }
    public int RequiredTechId { get; init; }
}