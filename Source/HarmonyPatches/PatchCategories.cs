namespace FilthCreatesTrash.HarmonyPatches;

// Each category is patched separately, so a failure in one of them (for example
// after another mod's update) doesn't stop the patches in the other categories.
public static class PatchCategories
{
    // Vanilla methods, not expected to change.
    public const string Vanilla = "Vanilla";

    // Compiler-generated vanilla lambdas, which can be renumbered by a game update.
    public const string VanillaLambdas = "VanillaLambdas";

    // Vanilla Expanded Framework and Vanilla Furniture Expanded.
    public const string VanillaExpanded = "VanillaExpanded";

    public const string CommonSense = "CommonSense";

    public const string CleaningAreaRelaunched = "CleaningAreaRelaunched";

    // Only read once, when patching, so the array isn't kept around.
    public static string[] All =>
    [
        Vanilla,
        VanillaLambdas,
        VanillaExpanded,
        CommonSense,
        CleaningAreaRelaunched,
    ];
}
