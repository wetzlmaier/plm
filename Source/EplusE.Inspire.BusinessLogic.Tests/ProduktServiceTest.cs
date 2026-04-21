using System;
using System.Security.Principal;
using EplusE.Inspire.DomainModel.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    /// <summary>
    /// Summary description for ProduktServiceTest
    /// </summary>
    [TestClass]
    public class ProduktServiceTest
    {
        public ProduktServiceTest()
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
        public void TestCreateProdukt()
        {
            var service = new BusinessService();

            var produkt = service.Produkt().CreateProdukt();
            Assert.AreEqual(1, produkt.Produktversionen.Count);

            var version1 = produkt.Produktversionen[0];
            Assert.AreEqual(1, version1.Nummer);
            Assert.AreEqual(produkt, version1.Produkt);

            var eintrag = version1.Statusverlauf[0];
            var identity = WindowsIdentity.GetCurrent();

            Assert.AreEqual(identity.Name, eintrag.Benutzer.Name);
            Assert.AreEqual(Enum.GetName(typeof(FreigabeStatus), FreigabeStatus.InBearbeitung), eintrag.Status.Bezeichnung);
        }

        [TestMethod]
        public void TestCreateProduktversion()
        {
            var service = new BusinessService();

            var produkt = service.Produkt().CreateProdukt();
            produkt.Bezeichnung = Guid.NewGuid().ToString();
            produkt.Nummer = produkt.Bezeichnung;
            produkt.Produktgruppe = EntityCreator.CreateProduktgruppe(service);
            Assert.AreEqual(1, produkt.Produktversionen.Count);

            var zuordnung = service.Crud<ProduktmerkmalZuordnung>().Create();
            var produktmerkmal = EntityCreator.CreateProduktmerkmal(service);
            zuordnung.ProduktmerkmalId = produktmerkmal.Id;
            produkt.Produktversionen[0].ProduktmerkmalZuordnungen.Add(zuordnung);
            produkt.Produktversionen[0].Auspraegungen.Add(produktmerkmal.Auspraegungen[0]);
            produkt.Produktversionen[0].Anweisungen.Add(EntityCreator.CreateAnweisung(service));
            service.Crud<Produktversion>().Save(produkt.Produktversionen[0]);

            produkt = service.Crud<Produktversion>().LoadById(produkt.Produktversionen[0].Id, new EntityView<Produktversion>(e=>e.Produkt, e=>e.ProduktmerkmalZuordnungen)).Produkt;
            var version2=service.Produkt().CreateProduktversion(produkt);
            zuordnung = service.Crud<ProduktmerkmalZuordnung>().Create();
            zuordnung.ProduktmerkmalId = EntityCreator.CreateProduktmerkmal(service).Id;
            version2.ProduktmerkmalZuordnungen.Add(zuordnung);

            Assert.AreEqual(2, produkt.Produktversionen.Count);
            Assert.AreEqual(2, version2.Nummer);
        }

        [TestMethod]
        public void TestLoadByNummer()
        {
            var service = new BusinessService();

            var produkt = service.Produkt().CreateProdukt();
            produkt.Nummer = "abc";
        }

        [TestMethod]
        public void TestLoadVersion()
        {
        }
    }
}
