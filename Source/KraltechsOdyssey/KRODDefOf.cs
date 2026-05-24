using RimWorld;
using Verse;

namespace KraltechsOdyssey;

/// <summary>Static def references resolved by the game at startup.</summary>
[DefOf]
public static class KRODDefOf
{
    public static ThingDef Turret_AutoMechChaingun = null!;
    public static ThingDef Turret_AutoMechLaserBlaster = null!;
    public static ThingDef Turret_AutoMechChargeCannon = null!;

    public static PawnGroupKindDef KROD_KraltechMechHive = null!;

    public static PawnKindDef Mech_SupremeApocriton = null!;

    public static PawnKindDef Mech_Dragon = null!;
    public static PawnKindDef Mech_HydraulicEmpress = null!;
    public static PawnKindDef Mech_Pestilence = null!;
    public static PawnKindDef Mech_DragonWarlord = null!;
    public static PawnKindDef Mech_HydraulicGuardian = null!;
    public static PawnKindDef Mech_MilitorQueen = null!;

    static KRODDefOf() => DefOfHelper.EnsureInitializedInCtor(typeof(KRODDefOf));
}
