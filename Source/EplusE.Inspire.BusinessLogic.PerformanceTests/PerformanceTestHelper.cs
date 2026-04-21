using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.PerformanceTests
{
    public static class PerformanceTestHelper
    {
        private const float correctionFactor = 1.5f;

        static PerformanceTestHelper()
        {
            // initialize the DAL before the tests
            using (RepositoryManager.Instance.Create())
            {
            }
        }

        public static DateTime StartTest()
        {
            return DateTime.Now;
        }

        public static void StopTest(DateTime start, long allowedDuration)
        {
            TimeSpan duration = (DateTime.Now - start);
            if (duration.TotalMilliseconds > allowedDuration * correctionFactor)
                Assert.Fail(string.Format("Test took to long. Expexted: {0} Actual: {1}.", allowedDuration * correctionFactor, duration.TotalMilliseconds));
            else
                Console.WriteLine("The test took {0} % of the allowed duration.", Math.Round(duration.TotalMilliseconds / allowedDuration / correctionFactor * 100));
        }
    }
}
