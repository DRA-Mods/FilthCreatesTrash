using System.Reflection;
using FilthCreatesTrash.GameComp;
using HarmonyLib;
using Verse;

namespace FilthCreatesTrash.HarmonyPatches;

[HarmonyPatch]
[HarmonyPatchCategory(PatchCategories.VanillaExpanded)]
public static class OnBinCleaned
{
    public static bool Prepare(MethodBase method)
    {
        // Only do a mod check for initial pass (is enabled globally)
        if (method == null)
            return FilthCreatesTrashModCore.settings.enableTrashOnBinsCleaning &&
                   ModLister.AllModsActiveNoSuffix(["VanillaExpanded.VFECore"]) &&
                   TargetMethod() != null;
        // Return true if a method is not null (is enabled for specific method)
        return true;
    }

    public static MethodBase TargetMethod()
    {
        const string target = "VanillaFurnitureEC.JobDriver_CleanBin";
        var type = AccessTools.TypeByName(target);
        if (type == null)
        {
            Log.Error($"[{FilthCreatesTrashModCore.ModName}] - (Vanilla Furniture Expanded compat) could not find target type, trash generation for cleaning bins will not work: '{target}'");
            return null;
        }

        var method = MethodUtil.GetLambda(type, "MakeNewToils", lambdaOrdinal: 1);
        if (method.IsError)
            Log.Error($"[{FilthCreatesTrashModCore.ModName}] - (Vanilla Furniture Expanded compat) trash generation for cleaning bins will not work. {method.error}");
        return method;
    }

    [HarmonyPrefix]
    [HarmonyInfix(typeof(ThingOwner), nameof(ThingOwner.ClearAndDestroyContents))]
    private static void ClearAndDestroyContentsPrefix(ThingOwner __instance, DestroyMode mode)
        => GameComponent_FilthCleaningTracker.Instance.Notify_FilthCleaned(__instance, mode);
}