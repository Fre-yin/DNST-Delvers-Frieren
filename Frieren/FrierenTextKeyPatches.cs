using HarmonyLib;

namespace FrierenPortrait;

[HarmonyPatch(typeof(TextKeyExtensions), nameof(TextKeyExtensions.GetNameText))]
internal static class FrierenNameTextPatch
{
    private static bool Prefix(string nameTextKey, ref string __result)
    {
        if (nameTextKey != FrierenGameplay.NameKey && nameTextKey != FrierenGameplay.LegacyNameKey) return true;
        __result = FrierenLocalization.Name;
        return false;
    }
}

[HarmonyPatch(typeof(TextKeyExtensions), nameof(TextKeyExtensions.GetText))]
internal static class FrierenRawNameTextPatch
{
    private static bool Prefix(string textKey, ref string __result)
    {
        if (textKey != FrierenGameplay.NameKey && textKey != FrierenGameplay.LegacyNameKey) return true;
        __result = FrierenLocalization.Name;
        return false;
    }
}

[HarmonyPatch(typeof(TextKeyExtensions), nameof(TextKeyExtensions.TryGetNameTextIncludeRemnant))]
internal static class FrierenRemnantNameTextPatch
{
    private static bool Prefix(string nameTextKey, ref string __result)
    {
        if (nameTextKey != FrierenGameplay.NameKey && nameTextKey != FrierenGameplay.LegacyNameKey) return true;
        __result = FrierenLocalization.Name;
        return false;
    }
}
