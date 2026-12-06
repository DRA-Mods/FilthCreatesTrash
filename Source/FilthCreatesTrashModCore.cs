using System;
using System.Reflection;
using FilthCreatesTrash.DefExtensions;
using FilthCreatesTrash.HarmonyPatches;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace FilthCreatesTrash;

public class FilthCreatesTrashModCore : Mod
{
    public const string ModName = "Filth Creates Trash";

    internal static Harmony Harmony { get; } = new("Dra.FilthCreatesTrash");
    public static FilthCreatesTrashModSettings settings;

    public FilthCreatesTrashModCore(ModContentPack content) : base(content)
    {
        settings = GetSettings<FilthCreatesTrashModSettings>();

        LongEventHandler.ExecuteWhenFinished(() =>
        {
            // Patch each category separately, so a failure in one doesn't stop the others.
            foreach (var category in PatchCategories.All)
            {
                try
                {
                    Harmony.PatchCategory(Assembly.GetExecutingAssembly(), category);
                }
                catch (Exception e)
                {
                    Log.Error($"[{ModName}] - failed to apply patches in category {category}:\n{e}");
                }
            }

            foreach (var def in DefDatabase<ThingDef>.AllDefs)
            {
                var guaranteed = def.GetModExtension<GuaranteedTrashExtension>();
                var special = def.GetModExtension<SpecialTrashExtension>();

                if (guaranteed != null)
                {
                    if (def.IsFilth)
                    {
                        if (guaranteed.trashType != null)
                            settings.guaranteedFilthToTrash[def] = guaranteed.trashType;
                    }
                    else Log.Error($"[{ModName}] - {def} has {nameof(GuaranteedTrashExtension)}, but is not filth. Ignoring.");
                }

                if (special is { weight: > 0 } && float.IsFinite(special.weight))
                    settings.rareTrashTypes[def] = special.weight;
            }
        });
    }

    public override void DoSettingsWindowContents(Rect inRect) => settings.DoSettingsWindowContents(inRect);

    public override string SettingsCategory() => ModName;
}