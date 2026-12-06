using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FilthCreatesTrash.HarmonyPatches;

[HarmonyPatch]
[HarmonyPatchCategory(PatchCategories.Vanilla)]
public static class OnFilthTrackerTryPickupFilth
{
    private static bool Prepare(MethodBase method) => method != null || (FilthCreatesTrashModCore.settings.enableTrashOnCarriedFilth && TargetMethod() != null);

    private static MethodBase TargetMethod()
    {
        var target = typeof(Pawn_FilthTracker).DeclaredMethod(nameof(Pawn_FilthTracker.TryPickupFilth));
        if (target != null)
            return target;

        Log.Error($"[{FilthCreatesTrashModCore.ModName}] - could not find Pawn_FilthTracker:TryPickupFilth, spawning trash when pawn's carried filth is removed won't work.");
        return null;
    }

    private static void Prefix() => OnFilthTrackerThinCarriedFilth.IsActive = true;

    private static void Finalizer() => OnFilthTrackerThinCarriedFilth.IsActive = false;
}