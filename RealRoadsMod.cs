using HarmonyLib;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;

namespace RealRoads
{
    public sealed class RealRoadsMod : DataOnlyMod
    {
        private const string HarmonyId = "realroads.mesh-alignment";
        private readonly Harmony harmony = new Harmony(HarmonyId);

        public RealRoadsMod(ModManifest manifest)
            : base(manifest)
        {
            harmony.PatchAll(typeof(RealRoadsMod).Assembly);
        }

        public override void RegisterPrototypes(ProtoRegistrator registrator)
        {
            registrator.RegisterData(new RoadPrototypeData());
        }

        public override void Dispose()
        {
            harmony.UnpatchAll(HarmonyId);
            base.Dispose();
        }
    }
}
