using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace KraltechsOdyssey;

[HarmonyPatch(typeof(ScenPart_PursuingMechanoids))]
[HarmonyPatch("FireRaid", MethodType.Normal)]
public static class Patch_ScenPart_PursuingMechanoids_FireRaid
{
    [HarmonyPrefix]
    public static bool Prefix(Map map)
    {
        IncidentDefOf.RaidEnemy.Worker.TryExecute(new IncidentParms()
        {
            forced = true,
            target = map,
            points = Mathf.Max(KraltechsOdysseyMod.Settings.PursuingRaidMinPoints, StorytellerUtility.DefaultThreatPointsNow(map) * KraltechsOdysseyMod.Settings.PursuingRaidPointMultiplier),
            faction = Faction.OfMechanoids,
            raidArrivalMode = PawnsArrivalModeDefOf.RandomDrop,
            raidStrategy = RaidStrategyDefOf.ImmediateAttack,
            pawnGroupKind = KRODDefOf.KROD_KraltechMechHive,
        });
        return false;
    }
}
