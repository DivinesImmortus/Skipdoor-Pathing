using HarmonyLib;
using Verse;

namespace SkipdoorPathing
{
    // Register any building whose defName matches VPE_Skipdoor when spawned.
    [HarmonyPatch(typeof(Thing), nameof(Thing.SpawnSetup))]
    public static class Skipdoor_SpawnSetup_Patch
    {
        static void Postfix(Thing __instance)
        {
            if (__instance.def?.defName == "VPE_Skipdoor" && __instance.Map != null)
            {
                MapComponent_SkipdoorNetwork.Get(__instance.Map)?.Register(__instance);
            }
        }
    }

    [HarmonyPatch(typeof(Thing), nameof(Thing.DeSpawn))]
    public static class Skipdoor_DeSpawn_Patch
    {
        static void Prefix(Thing __instance)
        {
            if (__instance.def?.defName == "VPE_Skipdoor" && __instance.Map != null)
            {
                MapComponent_SkipdoorNetwork.Get(__instance.Map)?.Deregister(__instance);
            }
        }
    }
}
