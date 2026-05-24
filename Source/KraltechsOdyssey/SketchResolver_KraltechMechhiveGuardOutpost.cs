using RimWorld;
using RimWorld.SketchGen;
using Verse;

namespace KraltechsOdyssey;

public class SketchResolver_KraltechMechhiveGuardOutpost : SketchResolver_MechhiveGuardOutpost
{
    public override void ResolveInt(SketchResolveParams parms)
    {
        if (!ModLister.CheckOdyssey("Mechhive guard outpost"))
            return;

        Sketch other = new();
        // 7x7 instead of 5x5 — gives 1-cell clearance around the 2x2 turret
        CellRect cellRect = CellRect.CenteredOn(IntVec3.Zero, 6, 6);

        foreach (IntVec3 edgeCell in cellRect.EdgeCells)
        {
            if (edgeCell.x != 0 && edgeCell.z != 0)
                other.AddThing(ThingDefOf.Barricade, edgeCell, Rot4.North, ThingDefOf.Steel);
        }

        foreach (IntVec3 cell in cellRect.ContractedBy(1).Cells)
            other.AddTerrain(TerrainDefOf.AncientTile, cell);

        ThingDef turretDef = Rand.Element(
            KRODDefOf.Turret_AutoMechChaingun,
            KRODDefOf.Turret_AutoMechLaserBlaster,
            KRODDefOf.Turret_AutoMechChargeCannon);

        // 2x2 turret anchor at southwest cell so it occupies the 4 center cells
        other.AddThing(turretDef, cellRect.CenterCell + new IntVec3(-1, 0, -1), Rot4.North);

        parms.sketch.Merge(other);
    }
}

