using CivAssembly.Enums;
using CivAssembly.Models.Combat;

namespace CivAssembly.Services.Combat;

public interface ICombatSimulator
{
    CombatPrediction GetPrediction(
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
        bool isVeteranD);
}