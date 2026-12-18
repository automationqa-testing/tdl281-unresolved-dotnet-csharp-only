using System.Collections.Generic;
using NUnit.Framework;
using OrderKit.Perf;

namespace OrderKit.Tests
{
    /// <summary>Partial coverage on purpose: BuildReport, RunWorkers and Circular* are NOT tested.</summary>
    [TestFixture]
    public class PerfPartialTests
    {
        private sealed class Repo : ICustomerRepo { public long TotalFor(string id) => 7L; }

        [Test]
        public void NPlusOneReturnsOneTotalPerId() =>
            CollectionAssert.AreEqual(new long[] { 7, 7 }, NPlusOne.TotalsPerCustomer(new Repo(), new[] { "a", "b" }));

        [Test]
        public void NestedLoopsCountMatches() =>
            Assert.AreEqual(2, LoopHotspots.CountMatchingCells(new[] { new[] { new[] { new[] { 1, 2 }, new[] { 2 } } } }, 2));

        [Test]
        public void ClassifierHandlesInvalidAndNational()
        {
            Assert.AreEqual("invalid", ShippingClassifier.Classify(0, "local", false, false, false));
            Assert.AreEqual("nat-mid-fragile-insured", ShippingClassifier.Classify(5, "national", false, true, true));
        }
    }
}
