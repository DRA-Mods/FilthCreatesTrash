using System.Reflection;
using FilthCreatesTrash.GameComp;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FilthCreatesTrash.HarmonyPatches;

[HarmonyPatch]
[HarmonyPatchCategory(PatchCategories.Vanilla)]
public class OnFilthTrackerThinCarriedFilth
{
    public static bool IsActive { get; set; } = false;

    private static bool Prepare(MethodBase method)
    {
        if (method != null)
            return true;

        return FilthCreatesTrashModCore.settings.enableTrashOnCarriedFilth && TargetMethod() != null;
    }

    private static MethodBase TargetMethod()
    {
        var method = typeof(Pawn_FilthTracker).DeclaredMethod(nameof(Pawn_FilthTracker.ThinCarriedFilth));
        if (method != null)
            return method;

        Log.Error($"[{FilthCreatesTrashModCore.ModName}] - trash generation on cleaning carried filth will not work, could not find {nameof(Pawn_FilthTracker)}:{nameof(Pawn_FilthTracker.ThinCarriedFilth)}");
        return null;
    }

    [HarmonyPrefix]
    [HarmonyInfix(typeof(Filth), nameof(Filth.ThinFilth))]
    private static void ConditionalThinFilthPrefix([HarmonyArgument("__instance")] Filth filth, [HarmonyOuter] [HarmonyArgument("__instance")] Pawn_FilthTracker tracker)
    {
        if (!IsActive)
            return;

        var map = tracker.pawn.MapHeld;
        if (map != null)
            GameComponent_FilthCleaningTracker.Instance.Notify_FilthCleaned(map, tracker.pawn.PositionHeld, filth, 1);
    }
}