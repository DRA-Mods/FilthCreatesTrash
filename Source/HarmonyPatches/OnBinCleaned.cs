using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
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

    private static void InterceptedClearAndDestroy(ThingOwner instance, DestroyMode destroyMode)
    {
        GameComponent_FilthCleaningTracker.Instance.Notify_FilthCleaned(instance, destroyMode);
        instance.ClearAndDestroyContents(destroyMode);
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instr, MethodBase baseMethod)
    {
        var target = AccessTools.DeclaredMethod(typeof(ThingOwner), nameof(ThingOwner.ClearAndDestroyContents));
        var replacement = MethodUtil.MethodOf(InterceptedClearAndDestroy);
        var patchCount = 0;

        foreach (var ci in instr)
        {
            if (ci.Calls(target))
            {
                ci.opcode = OpCodes.Call;
                ci.operand = replacement;

                patchCount++;
            }

            yield return ci;
        }

        const int expectedPatches = 1;
        if (patchCount != expectedPatches)
            Log.Error($"[{FilthCreatesTrashModCore.ModName}] - patched incorrect number of calls to ThingOwner.ClearAndDestroyContents (expected: {expectedPatches}, patched: {patchCount}) for method {MethodUtil.GetMemberName(baseMethod)}");
    }
}