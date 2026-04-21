using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.DomainModel.EntityFramework.Tests
{
    /// <summary>
    /// Summary description for NotifyPropertyChangedTest
    /// </summary>
    [TestClass]
    public class TranslationTest
    {
        public TranslationTest()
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
        public void TestTranslate()
        {
            var failedAssertions = new List<string>();

            foreach (var entityType in typeof(EntityWithBezeichnung).Assembly.GetExportedTypes())
            {
                if (!typeof(Entity).IsAssignableFrom(entityType) || entityType.IsAbstract)
                    continue;

                var translated = Translator.Translate(entityType);
                if (translated == null)
                    failedAssertions.Add("Missing translation for type " + entityType.Name);

                if (translated != null && !ValidationTest.ReplaceUml(translated).Contains(entityType.Name))
                    failedAssertions.Add("Translation incorrekt for type " + entityType.Name);

                foreach (PropertyInfo propertyInfo in entityType.GetProperties())
                {
                    var attributes = (BrowsableAttribute[])propertyInfo.GetCustomAttributes(typeof(BrowsableAttribute), true);
                    if (attributes.Length == 0 || !attributes[0].Browsable)
                        continue;

                    if (propertyInfo.GetCustomAttributes(typeof(NotMappedAttribute), true).Length > 0)
                        continue;

                    if (propertyInfo.GetCustomAttributes(typeof(ConcurrencyCheckAttribute), true).Length > 0)
                        continue;

                    if (propertyInfo.GetCustomAttributes(typeof(KeyAttribute), true).Length > 0)
                        continue;

                    if (propertyInfo.DeclaringType==typeof(DataErrorInfo))
                        continue;

                    translated = Translator.Translate(propertyInfo);
                    if (translated == null)
                        failedAssertions.Add("Missing translation for property " + entityType.Name + "." + propertyInfo.Name);

                    if (translated != null && !ValidationTest.ReplaceUml(translated).Contains(propertyInfo.Name))
                        failedAssertions.Add("Translation incorrekt for property " + entityType.Name + "." + propertyInfo.Name);
                }
            }

            foreach (string failedAssertion in failedAssertions)
                Console.WriteLine(failedAssertion);

            Assert.AreEqual(0, failedAssertions.Count);
        }
    }
}
