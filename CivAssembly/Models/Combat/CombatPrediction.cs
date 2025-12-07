namespace CivAssembly.Models.Combat;

public sealed class CombatPrediction
{
    // Attacker
    public int Attack { get; set; }
    public int CalculatedAttack { get; set; }
    public float WinChance { get; set; }

    // Defender
    public int Defense { get; set; }
    public int CalculatedDefense { get; set; }
}