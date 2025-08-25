using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SkipdoorPathing
{
    public class MapComponent_SkipdoorNetwork : MapComponent
    {
        public readonly List<Thing> skipdoors = new List<Thing>();
        private int lastRebuildTick = -1;
        private HashSet<IntVec3> cachedCells = new HashSet<IntVec3>();

        public MapComponent_SkipdoorNetwork(Map map) : base(map)
        {
        }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 600 == 0)
            {
                RebuildCache();
            }
        }

        public void Register(Thing t)
        {
            if (!skipdoors.Contains(t))
            {
                skipdoors.Add(t);
                cachedCells.Add(t.Position);
            }
        }

        public void Deregister(Thing t)
        {
            if (skipdoors.Remove(t))
            {
                cachedCells.Remove(t.Position);
            }
        }

        public bool IsSkipdoorCell(IntVec3 c) => cachedCells.Contains(c);

        public IEnumerable<Thing> ActiveSkipdoors(Pawn pawn)
        {
            // TODO: filter by faction/permissions if needed
            foreach (var s in skipdoors)
            {
                if (s.DestroyedOrNull()) continue;
                yield return s;
            }
        }

        private void RebuildCache()
        {
            if (lastRebuildTick == Find.TickManager.TicksGame) return;
            cachedCells.Clear();
            for (int i = skipdoors.Count - 1; i >= 0; i--)
            {
                var s = skipdoors[i];
                if (s.DestroyedOrNull() || s.Map != map)
                {
                    skipdoors.RemoveAt(i);
                    continue;
                }
                cachedCells.Add(s.Position);
            }
            lastRebuildTick = Find.TickManager.TicksGame;
        }

        public static MapComponent_SkipdoorNetwork Get(Map map)
        {
            return map.GetComponent<MapComponent_SkipdoorNetwork>();
        }
    }
}
