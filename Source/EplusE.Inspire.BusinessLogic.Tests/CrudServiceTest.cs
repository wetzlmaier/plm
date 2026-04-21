using System;
using EplusE.Inspire.DomainModel.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    /// <summary>
    /// Summary description for CrudTest
    /// </summary>
    [TestClass]
    public class CrudServiceTest
    {
        public CrudServiceTest()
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
        public void TestCrud()
        {
            var service = new BusinessService();

            var entity = service.Crud<Anweisungstyp>().Create();
            string bezeichnung = Guid.NewGuid().ToString();
            entity.Bezeichnung = bezeichnung;
            Assert.IsNotNull(entity);
            Assert.IsTrue(entity.IsTransient);
            service.Crud<Anweisungstyp>().Save(entity);
            Assert.IsTrue(entity.ChangeTracker.ChangeTrackingEnabled);
            Assert.IsFalse(entity.IsTransient);

            Assert.IsTrue(service.Crud<Anweisungstyp>().Exists(entity.Id));

            entity = service.Crud<Anweisungstyp>().LoadById(entity.Id);
            Assert.IsNotNull(entity);
            Assert.AreEqual(bezeichnung, entity.Bezeichnung);

            //Todo: Delete
            /*
            var id = entity.Id;
            service.Crud<Anweisungstyp>().Delete(entity);
            Assert.AreEqual(ObjectState.Deleted, entity.ChangeTracker.State);
            Assert.IsFalse(service.Crud<Anweisungstyp>().Exists(id));*/
        }
    }
}
