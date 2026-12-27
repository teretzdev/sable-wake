// Grid navigation for town guards: A* on a 1 m grid of walkable cells (WorldData.CanStand, radius 0.45),
// then a line-of-sight string pull. Port of src/game/nav.ts; paths match the TypeScript check.
// Engine-free, so CoreCheck can play it.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public static class TownNav
    {
        public const double Radius = 0.45; // guard body radius used for the grid (same as TownLaw.GuardRadius)
        public const double Step = 1.0; // grid cell size in metres
        public const double MinX = -74.0; // town land starts at x = -74.2 (WorldData.CanStand)
        public const double MinZ = -45.5; // town land starts at z = -45.6
        public const int Cols = 149; // cells from x = -74 to 74
        public const int Rows = 93; // cells from z = -45.5 to 46.5
        private const double Root2 = 1.4142135623730951;
        private const double LineStep = 0.25; // sample step of the straight-line walk test

        private static readonly int[] DirI = { 1, -1, 0, 0, 1, 1, -1, -1 };
        private static readonly int[] DirJ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        private static readonly double[] DirCost = { 1, 1, 1, 1, Root2, Root2, Root2, Root2 };
        private static sbyte[] _walkable;
        // Search buffers kept between calls so a guard re-plan does not make garbage every second.
        private static double[] _gScore, _hScore, _fScore;
        private static int[] _came;
        private static bool[] _closed;
        private static readonly List<int> _heap = new List<int>();

        public static double CellX(int i) => MinX + (i + 0.5) * Step;

        public static double CellZ(int j) => MinZ + (j + 0.5) * Step;

        // 1 = a guard can stand at the centre of this cell.
        private static sbyte[] Grid()
        {
            if (_walkable != null) return _walkable;
            var g = new sbyte[Cols * Rows];
            for (int j = 0; j < Rows; j++)
                for (int i = 0; i < Cols; i++)
                    g[j * Cols + i] = WorldData.CanStand(CellX(i), CellZ(j), Radius) ? (sbyte)1 : (sbyte)0;
            _walkable = g;
            return g;
        }

        // The walkable cell whose centre is nearest to (x, z); the lower cell index wins a tie.
        private static int NearestWalkable(double x, double z)
        {
            var g = Grid();
            int best = -1;
            double bestD = double.MaxValue;
            for (int j = 0; j < Rows; j++)
            {
                double cz = CellZ(j);
                for (int i = 0; i < Cols; i++)
                {
                    int idx = j * Cols + i;
                    if (g[idx] == 0) continue;
                    double dx = CellX(i) - x;
                    double dz = cz - z;
                    double d2 = dx * dx + dz * dz;
                    if (d2 < bestD || (d2 == bestD && idx < best))
                    {
                        bestD = d2;
                        best = idx;
                    }
                }
            }
            return best;
        }

        private static double Heuristic(int i, int j, int gi, int gj)
        {
            double dx = Math.Abs(i - gi);
            double dz = Math.Abs(j - gj);
            return dx + dz + (Root2 - 2) * Math.Min(dx, dz);
        }

        private static bool Less(double[] f, double[] h, int a, int b)
        {
            if (f[a] != f[b]) return f[a] < f[b];
            if (h[a] != h[b]) return h[a] < h[b];
            return a < b;
        }

        private static void Push(List<int> heap, double[] f, double[] h, int idx)
        {
            heap.Add(idx);
            int k = heap.Count - 1;
            while (k > 0)
            {
                int p = (k - 1) >> 1;
                if (!Less(f, h, heap[k], heap[p])) break;
                int t = heap[k];
                heap[k] = heap[p];
                heap[p] = t;
                k = p;
            }
        }

        private static int Pop(List<int> heap, double[] f, double[] h)
        {
            int top = heap[0];
            int last = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);
            if (heap.Count > 0)
            {
                heap[0] = last;
                int k = 0;
                for (; ; )
                {
                    int l = k * 2 + 1;
                    int r = l + 1;
                    int m = k;
                    if (l < heap.Count && Less(f, h, heap[l], heap[m])) m = l;
                    if (r < heap.Count && Less(f, h, heap[r], heap[m])) m = r;
                    if (m == k) break;
                    int t = heap[k];
                    heap[k] = heap[m];
                    heap[m] = t;
                    k = m;
                }
            }
            return top;
        }

        // A* over the walkable grid. Eight steps, no corner cutting. The heap order is
        // (cost so far + estimate, estimate, cell index), so both ports return the same path.
        private static List<int> FindCells(int start, int goal)
        {
            var g = Grid();
            int n = Cols * Rows;
            if (_gScore == null)
            {
                _gScore = new double[n];
                _hScore = new double[n];
                _fScore = new double[n];
                _came = new int[n];
                _closed = new bool[n];
            }
            var gScore = _gScore;
            var hScore = _hScore;
            var fScore = _fScore;
            var came = _came;
            var closed = _closed;
            for (int k = 0; k < n; k++)
            {
                gScore[k] = double.PositiveInfinity;
                came[k] = -1;
                closed[k] = false;
            }
            int gi = goal % Cols;
            int gj = goal / Cols;

            var heap = _heap;
            heap.Clear();
            hScore[start] = Heuristic(start % Cols, start / Cols, gi, gj);
            fScore[start] = hScore[start];
            gScore[start] = 0;
            Push(heap, fScore, hScore, start);

            int best = start;
            double bestH = hScore[start];
            bool reached = false;
            while (heap.Count > 0)
            {
                int cur = Pop(heap, fScore, hScore);
                if (closed[cur]) continue;
                closed[cur] = true;
                if (hScore[cur] < bestH)
                {
                    bestH = hScore[cur];
                    best = cur;
                }
                if (cur == goal)
                {
                    reached = true;
                    break;
                }
                int ci = cur % Cols;
                int cj = cur / Cols;
                for (int d = 0; d < 8; d++)
                {
                    int ni = ci + DirI[d];
                    int nj = cj + DirJ[d];
                    if (ni < 0 || ni >= Cols || nj < 0 || nj >= Rows) continue;
                    int nb = nj * Cols + ni;
                    if (g[nb] == 0 || closed[nb]) continue;
                    if (DirI[d] != 0 && DirJ[d] != 0)
                    {
                        // No corner cutting: both side cells must be walkable.
                        if (g[cj * Cols + ni] == 0 || g[nj * Cols + ci] == 0) continue;
                    }
                    double ng = gScore[cur] + DirCost[d];
                    if (ng < gScore[nb])
                    {
                        gScore[nb] = ng;
                        came[nb] = cur;
                        double hh = Heuristic(ni, nj, gi, gj);
                        hScore[nb] = hh;
                        fScore[nb] = ng + hh;
                        Push(heap, fScore, hScore, nb);
                    }
                }
            }

            // When the goal cannot be reached, end at the explored cell closest to it.
            int end = reached ? goal : best;
            var cells = new List<int>();
            for (int cur = end; cur != -1; cur = came[cur])
            {
                cells.Add(cur);
                if (cur == start) break;
            }
            cells.Reverse();
            return cells;
        }

        // A guard path from (x, z) to (tx, tz): the start cell centre, the smoothed corners and
        // the goal cell centre. Both ends snap to the nearest walkable cell centre.
        public static List<Poi> FindPath(double x, double z, double tx, double tz)
        {
            var result = new List<Poi>();
            int start = NearestWalkable(x, z);
            int goal = NearestWalkable(tx, tz);
            if (start < 0 || goal < 0) return result;
            var cells = FindCells(start, goal);
            var pts = new List<Poi>();
            foreach (int c in cells) pts.Add(new Poi(CellX(c % Cols), CellZ(c / Cols)));
            // String pull: from each anchor, jump to the farthest point the guard can walk to straight.
            result.Add(pts[0]);
            int i = 0;
            while (i < pts.Count - 1)
            {
                int j = i + 1;
                for (int k = pts.Count - 1; k > i; k--)
                {
                    if (LineClear(pts[i], pts[k]))
                    {
                        j = k;
                        break;
                    }
                }
                result.Add(pts[j]);
                i = j;
            }
            return result;
        }

        // True when a guard (radius 0.45) can walk the straight line from a to b.
        private static bool LineClear(Poi a, Poi b)
        {
            double dx = b.X - a.X;
            double dz = b.Z - a.Z;
            double dist = Math.Sqrt(dx * dx + dz * dz);
            int n = Math.Max(1, (int)Math.Ceiling(dist / LineStep));
            for (int k = 1; k < n; k++)
            {
                double t = (double)k / n;
                if (!WorldData.CanStand(a.X + dx * t, a.Z + dz * t, Radius)) return false;
            }
            return true;
        }
    }
}
