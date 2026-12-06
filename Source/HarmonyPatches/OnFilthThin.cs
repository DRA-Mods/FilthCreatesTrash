using System.Reflection;
using FilthCreatesTrash.GameComp;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace FilthCreatesTrash.HarmonyPatches;

// Each cleaning code path is a separate patch class, so each one can be in its own patch category.
public static class OnFilthThin
{
    public static void Notify(Filth filth)
    {
        var map = filth.MapHeld;
        if (map != null)
            GameComponent_FilthCleaningTracker.Instance.Notify_FilthCleaned(map, filth.PositionHeld, filth, 1);
    }

    [HarmonyPatch]
    [HarmonyPatchCategory(PatchCategories.Vanilla)]
    public static class Rain
    {
        private static bool Prepare(MethodBase method)
            => method != null || (FilthCreatesTrashModCore.settings.enableTrashOnRainCleaning && TargetMethod() != null);

        private static MethodBase TargetMethod()
        {
            var method = typeof(SteadyEnvironmentEffects).DeclaredMethod(nameof(SteadyEnvironmentEffects.DoCellSteadyEffects));
            if (method == null)
                Log.Error($"[{FilthCreatesTrashModCore.ModName}] - trash generation on cleaning by rain will not work, could not find {nameof(SteadyEnvironmentEffects)}:{nameof(SteadyEnvironmentEffects.DoCellSteadyEffects)}");
            return method;
        }

        [HarmonyPrefix]
        [HarmonyInfix(typeof(Filth), nameof(Filth.ThinFilth))]
        private static void ThinFilthPrefix(Filth __instance) => Notify(__instance);
    }

    [HarmonyPatch]
    [HarmonyPatchCategory(PatchCategories.VanillaLambdas)]
    public static class PawnCleaning
    {
        private static bool Prepare(MethodBase method)
            => method != null || (FilthCreatesTrashModCore.settings.enableTrashOnPawnCleaning && TargetMethod() != null);

        private static MethodBase TargetMethod()
        {
            var method = MethodUtil.GetLambda(typeof(JobDriver_CleanFilth), nameof(JobDriver_CleanFilth.MakeNewToils), lambdaOrdinal: 1);
            if (method.IsError)
                Log.Error($"[{FilthCreatesTrashModCore.ModName}] - trash generation on cleaning will not work. {method.error}");
            return method;
        }

        [HarmonyPrefix]
        [HarmonyInfix(typeof(Filth), nameof(Filth.ThinFilth))]
        private static void ThinFilthPrefix(Filth __instance) => Notify(__instance);
    }

    [HarmonyPatch]
    [HarmonyPatchCategory(PatchCategories.VanillaExpanded)]
    public static class SelfCleaningFloor
    {
        private static bool Prepare(MethodBase method)
            => method != null || (FilthCreatesTrashModCore.settings.enableTrashOnSelfCleaning && TargetMethod() != null);

        private static MethodBase TargetMethod()
        {
            const string methodName = "VEF.Maps.TerrainComp_SelfClean:FinishClean";
            var method = AccessTools.DeclaredMethod(methodName);
            if (method == null)
                Log.Error($"[{FilthCreatesTrashModCore.ModName}] - (Vanilla Expanded Framework compat) trash generation for self-cleaning floors will not work, could not find {methodName}");
            return method;
        }

        [HarmonyPrefix]
        [HarmonyInfix(typeof(Filth), nameof(Filth.ThinFilth))]
        private static void ThinFilthPrefix(Filth __instance) => Notify(__instance);
    }

    [HarmonyPatch]
    [HarmonyPatchCategory(PatchCategories.CommonSense)]
    public static class CommonSense
    {
        private static bool Prepare(MethodBase method)
            => method != null ||
               (FilthCreatesTrashModCore.settings.enableTrashOnPawnCleaning &&
                ModLister.AnyModActiveNoSuffix(["avilmask.CommonSense"]) &&
                TargetMethod() != null);

        private static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("CommonSense.Utility");
            var method = MethodUtil.GetLambda(type, "CleanFilthToil", lambdaOrdinal: 1);
            if (method.IsError)
                Log.Error($"[{FilthCreatesTrashModCore.ModName}] - (Common Sense compat) trash generation won't work on any Common Sense cleaning interactions. {method.error}");
            return method;
        }

        [HarmonyPrefix]
        [HarmonyInfix(typeof(Filth), nameof(Filth.ThinFilth))]
        private static void ThinFilthPrefix(Filth __instance) => Notify(__instance);
    }

    [HarmonyPatch]
    [HarmonyPatchCategory(PatchCategories.CleaningAreaRelaunched)]
    public static class CleaningAreaRelaunched
    {
        private static bool Prepare(MethodBase method)
            => method != null ||
               (FilthCreatesTrashModCore.settings.enableTrashOnPawnCleaning &&
                ModLister.AnyModActiveNoSuffix(["Cerule.CleaningAreaRelaunched"]) &&
                TargetMethod() != null);

        private static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("CleaningAreaRelaunched.JobDriver_CleanFilth_CleaningAreaRelaunched");
            var method = MethodUtil.GetLambda(type, nameof(JobDriver.MakeNewToils), lambdaOrdinal: 1);
            if (method.IsError)
                Log.Error($"[{FilthCreatesTrashModCore.ModName}] - (Cleaning Area Relaunched compat) trash generation won't work on any Cleaning Area Relaunched cleaning interactions. {method.error}");
            return method;
        }

        [HarmonyPrefix]
        [HarmonyInfix(typeof(Filth), nameof(Filth.ThinFilth))]
        private static void ThinFilthPrefix(Filth __instance) => Notify(__instance);
    }
}
