using System;
using System.Linq;

namespace OrderKit.Perf
{
    /// <summary>FIXTURE: one high-complexity method (cyclomatic complexity > 15).</summary>
    public static class ShippingClassifier
    {
        public static string Classify(double weight, string zone, bool express, bool fragile, bool insured)
        {
            if (weight <= 0) return "invalid";
            if (zone == "local")
            {
                if (weight < 1) return express ? "local-light-express" : "local-light";
                if (weight < 10) return fragile ? "local-mid-fragile" : "local-mid";
                return insured ? "local-heavy-insured" : "local-heavy";
            }
            else if (zone == "national")
            {
                if (weight < 1) return express ? "nat-light-express" : "nat-light";
                if (weight < 10) return fragile && insured ? "nat-mid-fragile-insured" : "nat-mid";
                if (weight < 30) return express ? "nat-heavy-express" : "nat-heavy";
                return "nat-freight";
            }
            else if (zone == "international")
            {
                if (express && fragile) return "intl-express-fragile";
                if (weight > 20 || insured) return "intl-heavy";
                return "intl-standard";
            }
            return "unrecognized-zone";
        }
    }
}
