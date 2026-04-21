using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.Tests.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.Common.Tests
{
    /// <summary>
    /// Summary description for EnumConverterTest
    /// </summary>
    [TestClass]
    public class EnumValueToStringConverterTest
    {
        public EnumValueToStringConverterTest()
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

        enum TestEnum
        {
            EnumValue1,
            [LocalizedDisplayName(typeof(TestEnum), "EnumValue2", typeof(Resources))]
            EnumValue2 = 2
        }

        [TestMethod]
        public void TestConvert()
        {
            var converter = new EnumValueToStringConverter<int>(typeof(TestEnum));
            Assert.AreEqual("Enum Value 2", converter.Convert(2, typeof(string), null, null));
        }

        [TestMethod]
        public void TestConvertBack()
        {
            var converter = new EnumValueToStringConverter<int>(typeof(TestEnum));
            Assert.AreEqual(2, converter.ConvertBack("Enum Value 2", typeof(int), null, null));
        }
    }
}
