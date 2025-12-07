using System.ComponentModel;

namespace CivAssembly.Enums;

public enum DifficultyModifier
{
    [Description("Chieftain")]
    Chieftain = 1,

    [Description("Warlord")]
    Warlord,

    [Description("Prince")]
    Prince,

    [Description("King")]
    King,

    [Description("Emperor")]
    Emperor
}