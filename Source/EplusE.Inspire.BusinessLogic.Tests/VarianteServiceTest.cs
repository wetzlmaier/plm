using System.Linq;
using EplusE.Inspire.DomainModel.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    /// <summary>
    /// Summary description for VarianteServiceTest
    /// </summary>
    [TestClass]
    public class VarianteServiceTest
    {
        public VarianteServiceTest()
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
            _service = new BusinessService();
        }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        private IBusinessService _service;

        [TestMethod]
        public void TestLoadAllAuspraegungen()
        {
            var merkmal1 = EntityCreator.CreateProduktmerkmal(_service);
            var auspraegung1 = EntityCreator.CreateAuspraegung(_service, merkmal1);
            _service.Crud<Auspraegung>().Save(auspraegung1);

            var merkmal2 = EntityCreator.CreateProduktmerkmal(_service);
            var auspraegung2 = EntityCreator.CreateAuspraegung(_service, merkmal2);
            _service.Crud<Auspraegung>().Save(auspraegung2);

            var auspraegungen1 = _service.Variante().LoadAllAuspraegungen(merkmal1);
            Assert.AreEqual(2, auspraegungen1.Count);
            Assert.AreEqual(1, (from a in auspraegungen1 where a.Id == auspraegung1.Id select a).Count());

            var auspraegungen2 = _service.Variante().LoadAllAuspraegungen(merkmal2);
            Assert.AreEqual(2, auspraegungen2.Count);
            Assert.AreEqual(1, (from a in auspraegungen2 where a.Id == auspraegung2.Id select a).Count());
        }
    }
}
