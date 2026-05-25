using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;

namespace KraltechsOdyssey;

[HarmonyPatch(typeof(MechClusterGenerator), nameof(MechClusterGenerator.GenerateClusterSketch))]
static class Patch_MechClusterGenerator_PointsCap
{
    const float NewCap = 60000f;

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (CodeInstruction instr in instructions)
        {
            if (instr.opcode == OpCodes.Ldc_R4 && instr.operand is float f && f == MechClusterGenerator.MaxPoints)
                yield return new CodeInstruction(OpCodes.Ldc_R4, NewCap);
            else
                yield return instr;
        }
    }
}
