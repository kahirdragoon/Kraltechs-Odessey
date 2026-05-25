using RimWorld;
using UnityEngine;
using Verse;

namespace KraltechsOdyssey;

public static class Patch_ScenPart_PursuingMechanoids_FireRaid
{
    public static bool Prefix(Map map)
    {
        FireKraltechRaid(map);
        return false;
    }

    public static bool PrefixNewTemp(Map map)
    {
        FireKraltechRaid(map);
        return false;
    }

    private static void FireKraltechRaid(Map map)
    {
        float points = Mathf.Max(KraltechsOdysseyMod.Settings.PursuingRaidMinPoints, StorytellerUtility.DefaultThreatPointsNow(map) * KraltechsOdysseyMod.Settings.PursuingRaidPointMultiplier);
        Log.Message($"[KROD] Firing pursuing mechanoid raid on {map} with points: {points}");
        IncidentDefOf.RaidEnemy.Worker.TryExecute(new IncidentParms()
        {
            forced = true,
            target = map,
            points = points,
            faction = Faction.OfMechanoids,
            raidArrivalMode = PawnsArrivalModeDefOf.RandomDrop,
            raidStrategy = RaidStrategyDefOf.ImmediateAttack,
            pawnGroupKind = KRODDefOf.KROD_KraltechMechHive,
        });
    }
}
