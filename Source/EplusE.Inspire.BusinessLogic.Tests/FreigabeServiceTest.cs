using System;
using System.Security.Principal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    /// <summary>
    /// Summary description for FreigabeServiceTest
    /// </summary>
    [TestClass]
    public class FreigabeServiceTest
    {
        public FreigabeServiceTest()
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
        [TestInitialize()]
        public void MyTestInitialize()
        {
            RepositoryManager.Instance = new TestRepositoryFactory();
        }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestCreateStatusverlauf()
        {
            var service = new BusinessService();

            var eintrag = service.Freigabe().CreateStatusverlauf(FreigabeStatus.InBearbeitung);
            var identity = WindowsIdentity.GetCurrent();

            Assert.AreEqual(identity.Name, eintrag.Benutzer.Name);
            Assert.AreEqual(Enum.GetName(typeof(FreigabeStatus), FreigabeStatus.InBearbeitung), eintrag.Status.Bezeichnung);

        }
    }
}
