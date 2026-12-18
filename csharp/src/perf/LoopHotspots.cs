using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

namespace OrderKit.Perf
{
    /// <summary>FIXTURE: nested loops, allocation inside a loop, shared state without a lock.</summary>
    public static class LoopHotspots
    {
        public static int CountMatchingCells(int[][][][] grid, int target)
        {
            int count = 0;
            for (int a = 0; a < grid.Length; a++)
                for (int b = 0; b < grid[a].Length; b++)
                    for (int c = 0; c < grid[a][b].Length; c++)
                        for (int d = 0; d < grid[a][b][c].Length; d++)
                            if (grid[a][b][c][d] == target) count++;
            return count;
        }

        public static string BuildReport(int rows)
        {
            string report = "";
            for (int i = 0; i < rows; i += 1)
            {
                var scratch = new long[10_000];
                report += "row " + i + ": " + scratch.Length + "\n";
            }
            return report;
        }

        private static int _counter;

        public static int RunWorkers(int n)
        {
            var threads = new List<Thread>();
            for (int i = 0; i < n; i++)
            {
                var t = new Thread(() => { int cur = _counter; Thread.Yield(); _counter = cur + 1; });
                t.Start();
                threads.Add(t);
            }
            foreach (Thread t in threads) t.Join();
            return _counter; // no lock: lost updates
        }
    }
}
