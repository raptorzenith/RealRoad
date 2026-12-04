using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Mafi;
using Mafi.Core.Roads;

namespace RealRoads
{
    [HarmonyPatch]
    internal static class RoadRoutePreference
    {
        private static readonly FieldInfo DistanceField =
            AccessTools.Field(typeof(RoadGraphPath), nameof(RoadGraphPath.TotalDistance));
        private static readonly MethodInfo PreferenceMethod =
            AccessTools.Method(typeof(RoadRoutePreference), nameof(GetPreferredDistance));

        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                AccessTools.TypeByName("Mafi.Core.PathFinding.VehiclePathFinder"),
                "continueSearchForRoadShortcuts");
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldfld && Equals(instruction.operand, DistanceField))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = PreferenceMethod;
                }

                yield return instruction;
            }
        }

        private static Fix32 GetPreferredDistance(RoadGraphPath path)
        {
            foreach (var segment in path.Path)
            {
                if (segment.Entity.RoadProto is RoadEntityProtoBase road
                    && road.Graphics is RealRoadGraphics)
                {
                    // The game applies its own 1/2 multiplier after reading this value.
                    return path.TotalDistance / 2;
                }
            }

            return path.TotalDistance;
        }
    }
}
