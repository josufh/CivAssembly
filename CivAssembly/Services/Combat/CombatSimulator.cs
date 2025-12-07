using CivAssembly.Enums;
using CivAssembly.Models.Combat;
using CivAssembly.Models.Units;
using CivAssembly.Services.Units;

namespace CivAssembly.Services.Combat;

public sealed class CombatSimulator(IUnitFactory unitFactory) : ICombatSimulator
{
    public CombatPrediction GetPrediction(
        UnitId attackerId,
        bool isBarbarian,
        bool isVeteranA,
        MovementRemaining movementRemaining,
        DifficultyModifier difficulty,
        bool isPlayer,
        UnitId defenderId,
        TerrainModifier terrainModifier,
        FortificationModifier fortificationModifier,
        bool isAi,
        bool inCity,
        bool withWalls,
        bool hasPalace,
        bool isVeteranD)
    {
        CombatPrediction prediction = new();

        Unit attacker = unitFactory.GenerateUnitFromId(attackerId);
        
        int attack = attacker.Attack * 8;
        if (isBarbarian)
        {
            attack *= (int)difficulty / 4;
            if (isAi) attack /= 2;
            if (inCity && hasPalace) attack /= 2;
        }
        if (isVeteranA) attack += attack/2;
        switch (movementRemaining)
        {
            case MovementRemaining.TwoThirds: attack *= 2/3; break;
            case MovementRemaining.OneTird: attack *= 1/3; break;
        }
        if (isBarbarian && difficulty is DifficultyModifier.Chieftain or DifficultyModifier.Warlord)
            attack /= 2;
        if (isPlayer && difficulty is DifficultyModifier.Chieftain)
            attack *= 2;
        
        prediction.Attack = attacker.Attack;
        prediction.CalculatedAttack = attack;

        Unit defender = unitFactory.GenerateUnitFromId(defenderId);

        int defense = defender.Defense;
        if (defender.Domain is UnitDomain.Land)
        {
            defense *= (int)terrainModifier;
            defense *= (int)fortificationModifier;
        }
        if (defender.Domain is UnitDomain.Air)
            defense *= 8;

        if (attacker.Attack is 12 && inCity && withWalls && defender.Domain is not UnitDomain.Air)
            defense = defender.Defense * (int)terrainModifier;

        if (isVeteranD)
            defense += defense/2;

        prediction.Defense = defender.Defense;
        prediction.CalculatedDefense = defense;

        if (attack > defense)
            prediction.WinChance = 1 - ((float)defense - 1)/((float)attack * 2);
        else
            prediction.WinChance = ((float)attack + 1)/((float)defense * 2);

        return prediction;
    }
}