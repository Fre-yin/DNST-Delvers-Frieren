using Il2CppInterop.Runtime;

namespace FrierenPortrait;

internal static class FrierenVisualMigration
{
    internal static bool Normalize(UnitProfileComponentSaveData saved)
    {
        if (saved == null || saved.ProfileKey != FrierenIds.ProfileKey
            || saved.HairType != FrierenIds.CustomHairType
            || saved.EyesType != EyesType.Blue) return false;
        saved.EyesType = EyesType.Green;
        return true;
    }
}
