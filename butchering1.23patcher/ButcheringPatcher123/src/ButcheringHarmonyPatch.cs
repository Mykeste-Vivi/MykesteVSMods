using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Vintagestory.API.Common;

namespace ButcheringHarmonyPatch
{
    public class ButcheringPatchSystem : ModSystem
    {
        private Harmony patcher;

        public override void Start(ICoreAPI api)
        {
            if (!Harmony.HasAnyPatches("ButcherPatch.patch.butcheringpatcher"))
            {
                patcher = new Harmony("ButcherPatch.patch.butcheringpatcher");
                patcher.PatchCategory("ButcherPatch.patch.butcheringpatcher");
            }
        }

        public override void Dispose()
        {
            patcher?.UnpatchAll("ButcherPatch.patch.butcheringpatcher");
        }
    }

    [HarmonyPatchCategory("ButcherPatch.patch.butcheringpatcher")]
    [HarmonyPatch]
    public static class AnimationFieldTranspiler
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            // Add any other methods found in ILSpy here
            var workstationType = AccessTools.TypeByName("Butchering.src.common.block.BlockButcherWorkstation");
            if (workstationType != null)
            {
                var interactStep = AccessTools.Method(workstationType, "OnBlockInteractStep");
                if (interactStep != null) yield return interactStep;
            }
        }

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo newField = AccessTools.Field(typeof(AnimationMetaData), "SuppressDefaultAnimation");

            foreach (var instruction in instructions)
            {
                // When loading a broken assembly, Harmony preserves the unresolved MemberInfo/FieldInfo operand
                if ((instruction.opcode == OpCodes.Stfld || instruction.opcode == OpCodes.Ldfld) &&
                    instruction.operand is MemberInfo member &&
                    member.Name == "SupressDefaultAnimation")
                {
                    instruction.operand = newField;
                }

                yield return instruction;
            }
        }
    }
}