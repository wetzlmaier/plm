using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Resources;
using EplusE.Inspire.Common.ComponentModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.DomainModel.EntityFramework.Tests
{
    /// <summary>
    /// Summary description for UnitTest1
    /// </summary>
    [TestClass]
    public class ValidationTest
    {
        public ValidationTest()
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
        public void TestValidation()
        {
            var failedAssertions = new List<string>();
            foreach (var entityType in typeof(EntityWithBezeichnung).Assembly.GetExportedTypes())
            {
                if (typeof(Entity).IsAssignableFrom(entityType) && !entityType.IsAbstract)
                    TestIfResourceNameExists(entityType, failedAssertions);
            }

            foreach (string failedAssertion in failedAssertions)
                Console.WriteLine(failedAssertion);

            Assert.AreEqual(0, failedAssertions.Count);
        }

        private void TestIfResourceNameExists(Type entityType, List<string> failedAssertions)
        {
            var resourceManager = new ResourceManager(entityType.Assembly.GetName().Name + ".Properties.Resources", entityType.Assembly);

            foreach (var propertyInfo in entityType.GetProperties())
            {
                if (propertyInfo.DeclaringType==typeof(DataErrorInfo))
                    continue;

                foreach (var attribute in propertyInfo.GetCustomAttributes(true))
                {
                    string resourceName = propertyInfo.DeclaringType.Name + propertyInfo.Name;

                    switch (attribute.GetType().Name)
                    {
                        case "RequiredAttribute":
                            resourceName += "Required";
                            if (resourceName != ((RequiredAttribute)attribute).ErrorMessageResourceName)
                                failedAssertions.Add(string.Format("Wrong resource name '{0}' should be '{1}'",
                                    ((RequiredAttribute)attribute).ErrorMessageResourceName, resourceName));
                            break;

                        case "RangeAttribute":
                            resourceName += "Range";
                            if (resourceName != ((RangeAttribute)attribute).ErrorMessageResourceName)
                                failedAssertions.Add(string.Format("Wrong resource name '{0}' should be '{1}'",
                                    ((RangeAttribute)attribute).ErrorMessageResourceName, resourceName));
                            break;

                        case "StringLengthAttribute":
                            resourceName += "Length";
                            if (resourceName != ((StringLengthAttribute)attribute).ErrorMessageResourceName)
                                failedAssertions.Add(string.Format("Wrong resource name '{0}' should be '{1}'",
                                    ((StringLengthAttribute)attribute).ErrorMessageResourceName, resourceName));
                            break;

                        case "LocalizedDisplayNameAttribute":
                            resourceName += "DisplayName";
                            if (resourceName != ((LocalizedDisplayNameAttribute)attribute).DisplayNameResourceName)
                                failedAssertions.Add(string.Format("Wrong resource name '{0}' should be '{1}'",
                                    ((LocalizedDisplayNameAttribute)attribute).DisplayNameResourceName, resourceName));
                            break;
                        default:
                            continue;
                    }

                    var value = resourceManager.GetString(resourceName);
                    if (value == null)
                        failedAssertions.Add(resourceName + " is missing.");
                }
            }
        }

        public static string ReplaceUml(string str)
        {
            return str.Replace("ä", "ae").Replace("ö", "oe").Replace("ü", "ue").Replace("Ä", "Ae").Replace("Ö", "Oe").Replace(
                "Ü", "Ue");
        }
    }
}
