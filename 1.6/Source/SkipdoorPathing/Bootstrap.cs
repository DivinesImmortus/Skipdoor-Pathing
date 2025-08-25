using HarmonyLib;
using Verse;

namespace SkipdoorPathing
{
    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        static Bootstrap()
        {
            var harmony = new Harmony("SkipdoorPathing.Mod");
            harmony.PatchAll();
        }
    }
}
