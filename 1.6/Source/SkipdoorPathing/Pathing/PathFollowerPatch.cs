using HarmonyLib;
using Verse;
using Verse.AI;

namespace SkipdoorPathing.Pathing
{
    [HarmonyPatch(typeof(Pawn_PathFollower), nameof(Pawn_PathFollower.StartPath))]
    public static class Pawn_PathFollower_StartPath_Patch
    {
        private static ThingDef skipdoorDef;
        private static readonly AccessTools.FieldRef<Pawn_PathFollower, Pawn> pawnRef = AccessTools.FieldRefAccess<Pawn_PathFollower, Pawn>("pawn");

        static void Prefix(Pawn_PathFollower __instance, ref LocalTargetInfo dest, ref PathEndMode peMode)
        {
            var pawn = pawnRef(__instance);
            if (pawn == null || pawn.Map == null) return;
            if (!dest.IsValid || dest.Cell == pawn.Position) return;
            if ((pawn.Position - dest.Cell).LengthHorizontalSquared < 100) return; // short walks
            var network = MapComponent_SkipdoorNetwork.Get(pawn.Map);
            if (network == null) return;
            if (skipdoorDef == null) skipdoorDef = DefDatabase<ThingDef>.GetNamedSilentFail("VPE_Skipdoor");
            if (skipdoorDef == null) return;

            Thing bestEntrance = null, bestExit = null;
            int bestScore = 0;
            int direct = (pawn.Position - dest.Cell).LengthManhattan;
            foreach (var entrance in network.ActiveSkipdoors(pawn))
            {
                if (entrance.def != skipdoorDef) continue;
                int distStartToEntrance = (pawn.Position - entrance.Position).LengthManhattan;
                if (distStartToEntrance > 50) continue;
                foreach (var exit in network.ActiveSkipdoors(pawn))
                {
                    if (exit == entrance || exit.def != skipdoorDef) continue;
                    int distExitToDest = (exit.Position - dest.Cell).LengthManhattan;
                    int portalPath = distStartToEntrance + distExitToDest + 12; // overhead
                    int improvement = direct - portalPath;
                    if (improvement > 25 && improvement > bestScore)
                    {
                        bestScore = improvement;
                        bestEntrance = entrance;
                        bestExit = exit;
                    }
                }
            }
            if (bestEntrance != null && bestExit != null)
            {
                bool entranceStandable = bestEntrance.def.passability == Traversability.Standable;
                PortalRouteManager.SetPending(pawn, dest.Cell, bestEntrance.Position, bestExit.Position, entranceStandable);
                dest = bestEntrance;
                peMode = entranceStandable ? PathEndMode.OnCell : PathEndMode.Touch;
            }
        }
    }

    [HarmonyPatch(typeof(Pawn_PathFollower), nameof(Pawn_PathFollower.PatherTick))]
    public static class Pawn_PathFollower_PatherTick_Patch
    {
        private static ThingDef skipdoorDef;
        private static readonly AccessTools.FieldRef<Pawn_PathFollower, Pawn> pawnRef = AccessTools.FieldRefAccess<Pawn_PathFollower, Pawn>("pawn");
        private static readonly AccessTools.FieldRef<Thing, IntVec3> positionIntRef = AccessTools.FieldRefAccess<Thing, IntVec3>("positionInt");

        static void Postfix(Pawn_PathFollower __instance)
        {
            var pawn = pawnRef(__instance);
            if (pawn == null || pawn.Map == null) return;
            IntVec3 entrancePortal, exitPortal; bool entranceStandable;
            if (!PortalRouteManager.TryGetRoute(pawn, out entrancePortal, out exitPortal, out entranceStandable)) return;
            if (skipdoorDef == null) skipdoorDef = DefDatabase<ThingDef>.GetNamedSilentFail("VPE_Skipdoor");
            if (skipdoorDef == null) return;

            // Check arrival: either standing on entrance (standable) or adjacent (touch mode)
            bool atEntrance = pawn.Position == entrancePortal;
            if (!atEntrance && !entranceStandable)
            {
                int dx = pawn.Position.x - entrancePortal.x;
                int dz = pawn.Position.z - entrancePortal.z;
                if (dx * dx + dz * dz <= 2) atEntrance = true; // adjacent (including diagonals)
            }
            if (!atEntrance) return;

            positionIntRef(pawn) = exitPortal;
            pawn.Notify_Teleported(true, false);
            if (pawn.pather != null) pawn.pather.StopDead();
            IntVec3 finalDest;
            if (PortalRouteManager.TryConsumeFinal(pawn, out finalDest))
            {
                pawn.pather.StartPath(finalDest, PathEndMode.OnCell);
            }
        }
    }
}
