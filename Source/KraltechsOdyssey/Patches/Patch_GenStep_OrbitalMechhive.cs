using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace KraltechsOdyssey;

[HarmonyPatch(typeof(GenStep_OrbitalMechhive), "GenerateMiniStructures")]
public static class Patch_GenStep_OrbitalMechhive_GenerateMiniStructures
{
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        FieldInfo combatField = AccessTools.Field(typeof(PawnGroupKindDefOf), nameof(PawnGroupKindDefOf.Combat));
        FieldInfo mechVariantField = AccessTools.Field(typeof(KRODDefOf), nameof(KRODDefOf.KROD_KraltechMechHive));

        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.LoadsField(combatField))
                yield return new CodeInstruction(OpCodes.Ldsfld, mechVariantField);
            else
                yield return instruction;
        }
    }
}

[HarmonyPatch(typeof(GenStep_OrbitalMechhive), "GenerateCerebrexCore")]
public static class Patch_GenStep_OrbitalMechhive_GenerateCerebrexCore
{
    [HarmonyPostfix]
    public static void Postfix(Map map)
    {
        List<Pawn> pawns = [];
        Thing core = map.listerThings.ThingsOfDef(ThingDefOf.CerebrexCore).FirstOrDefault();
        IntVec3 origin = core?.OccupiedRect().ClosestCellTo(map.Center) ?? map.Center;
        for (int i = 0; i < 2; i++)
        {
            Pawn pawn = PawnGenerator.GeneratePawn(KRODDefOf.Mech_SupremeApocriton, Faction.OfMechanoids);
            if (!CellFinder.TryFindRandomCellNear(origin, map, 20,
                    c => c.Walkable(map) && c.DistanceTo(origin) >= 10, out IntVec3 pos))
                pos = CellFinder.RandomClosewalkCellNear(origin, map, 25);
            GenSpawn.Spawn(pawn, pos, map);
            pawns.Add(pawn);
        }
        LordMaker.MakeNewLord(Faction.OfMechanoids, new LordJob_DefendCerebrexCore(map.Center), map, pawns);
    }
}
