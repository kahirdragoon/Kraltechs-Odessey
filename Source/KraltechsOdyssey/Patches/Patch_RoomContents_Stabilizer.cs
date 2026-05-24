using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace KraltechsOdyssey;

[HarmonyPatch(typeof(RoomContents_Stabilizer), nameof(RoomContents_Stabilizer.FillRoom))]
public static class Patch_RoomContents_Stabilizer_FillRoom
{
    private static readonly PawnKindDef[] GuardKinds =
    [
        KRODDefOf.Mech_Dragon,
        KRODDefOf.Mech_HydraulicEmpress,
        KRODDefOf.Mech_Pestilence,
        KRODDefOf.Mech_DragonWarlord,
        KRODDefOf.Mech_HydraulicGuardian,
        KRODDefOf.Mech_MilitorQueen,
    ];

    [HarmonyPostfix]
    public static void Postfix(Map map, LayoutRoom room, Faction faction)
    {
        List<Pawn> pawns = [];
        for (int i = 0; i < 2; i++)
        {
            Pawn pawn = PawnGenerator.GeneratePawn(Rand.Element(GuardKinds), faction);
            IntVec3 pos = CellFinder.RandomClosewalkCellNear(room.Boundary.CenterCell, map, 5);
            GenSpawn.Spawn(pawn, pos, map);
            pawns.Add(pawn);
        }
        LordMaker.MakeNewLord(faction, new LordJob_DefendPoint(room.Boundary.CenterCell, addFleeToil: false), map, pawns);
    }
}
