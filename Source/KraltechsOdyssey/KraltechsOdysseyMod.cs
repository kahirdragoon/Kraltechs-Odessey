using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace KraltechsOdyssey;

/// <summary>Mod entry point — handles settings registration.</summary>
public class KraltechsOdysseyMod : Mod
{
    public static KraltechsOdysseySettings Settings { get; private set; } = null!;

    public KraltechsOdysseyMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<KraltechsOdysseySettings>();
        Harmony.DEBUG = true;
        var harmony = new Harmony("kahirdragoon.kraltechsodyssey");
        harmony.PatchAll();
        harmony.Patch(
            AccessTools.Method(typeof(ScenPart_PursuingMechanoids), "FireRaid"),
            prefix: new HarmonyMethod(typeof(Patch_ScenPart_PursuingMechanoids_FireRaid), nameof(Patch_ScenPart_PursuingMechanoids_FireRaid.Prefix))
        );
        harmony.Patch(
            AccessTools.Method(typeof(ScenPart_PursuingMechanoids), "FireRaid_NewTemp"),
            prefix: new HarmonyMethod(typeof(Patch_ScenPart_PursuingMechanoids_FireRaid), nameof(Patch_ScenPart_PursuingMechanoids_FireRaid.PrefixNewTemp))
        );
        AccessTools.Field(typeof(GenStep_OrbitalMechhive), "NumGuardOutposts")
            .SetValue(null, new IntRange(12, 15));
        AccessTools.Field(typeof(GenStep_OrbitalMechhive), "GuardOutpostPointsRange")
            .SetValue(null, new IntRange(8000, 8000));
        AccessTools.Field(typeof(CompMechhiveAssembler), "MaxThreatPointsCurve")
            .SetValue(null, new SimpleCurve { new CurvePoint(0f, 4000f) });
    }

    public override string SettingsCategory() => "Kraltechs Odyssey";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);
        listing.Label($"Pursuing mechanoid raid min points: {Settings.PursuingRaidMinPoints:0}");
        Settings.PursuingRaidMinPoints = (int)listing.Slider(Settings.PursuingRaidMinPoints, 1000f, 50000f);
        listing.Label($"Pursuing mechanoid raid point multiplier: {Settings.PursuingRaidPointMultiplier:0.0}x");
        Settings.PursuingRaidPointMultiplier = listing.Slider(Settings.PursuingRaidPointMultiplier, 0.5f, 10f);
        listing.End();
    }
}

public class KraltechsOdysseySettings : ModSettings
{
    public int PursuingRaidMinPoints = 15000;
    public float PursuingRaidPointMultiplier = 3f;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref PursuingRaidMinPoints, "pursuingRaidMinPoints", 15000);
        Scribe_Values.Look(ref PursuingRaidPointMultiplier, "pursuingRaidPointMultiplier", 3f);
    }
}
