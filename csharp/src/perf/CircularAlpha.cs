using System.Text;

namespace OrderKit.Perf
{
    /// <summary>FIXTURE: circular dependency with CircularBeta.</summary>
    public static class CircularAlpha
    {
        public static string Ping(int depth) => depth <= 0 ? "ping" : "ping>" + CircularBeta.Pong(depth - 1);
    }
}
