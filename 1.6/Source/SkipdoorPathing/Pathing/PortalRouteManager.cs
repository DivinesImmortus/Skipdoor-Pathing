using System.Collections.Generic;
using Verse;

namespace SkipdoorPathing.Pathing
{
    internal static class PortalRouteManager
    {
        private static readonly Dictionary<Pawn, IntVec3> originalDestination = new Dictionary<Pawn, IntVec3>();
        private static readonly Dictionary<Pawn, IntVec3> targetExitPortal = new Dictionary<Pawn, IntVec3>();
        private static readonly Dictionary<Pawn, IntVec3> targetEntrancePortal = new Dictionary<Pawn, IntVec3>();
        private static readonly Dictionary<Pawn, bool> entranceStandable = new Dictionary<Pawn, bool>();

        public static void SetPending(Pawn pawn, IntVec3 finalDest, IntVec3 entrancePortal, IntVec3 exitPortal, bool entranceIsStandable)
        {
            originalDestination[pawn] = finalDest;
            targetEntrancePortal[pawn] = entrancePortal;
            targetExitPortal[pawn] = exitPortal;
            entranceStandable[pawn] = entranceIsStandable;
        }

        public static bool TryGetRoute(Pawn pawn, out IntVec3 entrancePortal, out IntVec3 exitPortal, out bool entranceIsStandable)
        {
            if (targetEntrancePortal.TryGetValue(pawn, out entrancePortal) && targetExitPortal.TryGetValue(pawn, out exitPortal))
            {
                entranceIsStandable = entranceStandable.TryGetValue(pawn, out var standable) && standable;
                return true;
            }
            entrancePortal = IntVec3.Invalid;
            exitPortal = IntVec3.Invalid;
            entranceIsStandable = true;
            return false;
        }

        public static bool TryGetExit(Pawn pawn, out IntVec3 exitPortal)
        {
            return targetExitPortal.TryGetValue(pawn, out exitPortal);
        }

        public static bool TryConsumeFinal(Pawn pawn, out IntVec3 finalDest)
        {
            if (originalDestination.TryGetValue(pawn, out finalDest))
            {
                originalDestination.Remove(pawn);
                targetExitPortal.Remove(pawn);
                targetEntrancePortal.Remove(pawn);
                entranceStandable.Remove(pawn);
                return true;
            }
            finalDest = IntVec3.Invalid; // ensure out param assigned
            return false;
        }
    }
}
