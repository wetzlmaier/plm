using System;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    /// <summary>
    /// Summary description for UnitTest1
    /// </summary>
    [TestClass]
    public class TestSelfTracking
    {
        public TestSelfTracking()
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
        public void TestCreate()
        {
            var service = new BusinessService();

            var entity = service.Crud<Anweisungstyp>().Create();
            Assert.AreEqual(ObjectState.Added, entity.ChangeTracker.State);
            Assert.IsTrue(entity.ChangeTracker.ChangeTrackingEnabled);
        }

        [TestMethod]
        public void TestObjectGraph()
        {
            var arbeitsplatzgruppeService = new BusinessService().Crud<Arbeitsplatzgruppe>();
            var ag1 = arbeitsplatzgruppeService.Create();
            ag1.Bezeichnung = Guid.NewGuid().ToString();
            arbeitsplatzgruppeService.Save(ag1);
            var ag2 = arbeitsplatzgruppeService.Create();
            ag2.Bezeichnung = Guid.NewGuid().ToString();
            arbeitsplatzgruppeService.Save(ag2);

            var prozessmodulService = new BusinessService().Crud<Prozessmodul>();
            var pm = prozessmodulService.Create();
            pm.Bezeichnung = Guid.NewGuid().ToString();
            pm.Arbeitsplatzgruppe = ag1;
            prozessmodulService.Save(pm);

            //ag2 = arbeitsplatzgruppeService.LoadById(ag2.Id);
            //pm = prozessmodulService.LoadById(pm.Id);
            pm.Arbeitsplatzgruppe = ag2;

            prozessmodulService.Save(pm);
        }
    }
}
