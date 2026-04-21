using System;
using EplusE.Inspire.DomainModel.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.PerformanceTests
{
    /// <summary>
    /// Summary description for UnitTest1
    /// </summary>
    [TestClass]
    public class StammdatenTest
    {
        public StammdatenTest()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestAnweisungstyp()
        {
            var bl = new CrudService<Anweisungstyp>(null);
            DateTime start = PerformanceTestHelper.StartTest();
            for (int i = 0; i < 5; i++)
            {
                //bl.CreateAnweisungstyp("Typ:" + i);
            }

            PerformanceTestHelper.StopTest(start, 5000);
        }
    }
}
