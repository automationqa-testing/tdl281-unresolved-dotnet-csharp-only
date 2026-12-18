namespace OrderKit.Perf
{
    /// <summary>FIXTURE: circular dependency with CircularAlpha.</summary>
    public static class CircularBeta
    {
        public static string Pong(int depth) => depth <= 0 ? "pong" : "pong>" + CircularAlpha.Ping(depth - 1);
    }
}
