using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OrderKit.Perf
{
    /// <summary>FIXTURE (fake data): N+1 query. One repository call per id inside a loop.</summary>
    public interface ICustomerRepo { long TotalFor(string customerId); }

    public static class NPlusOne
    {
        public static List<long> TotalsPerCustomer(ICustomerRepo repo, IEnumerable<string> ids)
        {
            var totals = new List<long>();
            foreach (string id in ids)
            {
                totals.Add(repo.TotalFor(id));
            }
            return totals;
        }
    }
}
