using System;
using System.Threading;
using System.Windows.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.Variantenmanagement.Tests
{
    /// <summary>
    /// Summary description for CompositionTest
    /// </summary>
    [TestClass]
    public class CompositionTest
    {
        public CompositionTest()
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

        private App _app;

        [TestMethod]
        public void TestStartup()
        {
            _app = new App();
            _app.InitializeComponent();

            var thread = new Thread(Shutdown);
            thread.Start();

            _app.Run();
        }

        private void Shutdown()
        {
            Thread.Sleep(5000);
            _app.Dispatcher.Invoke(DispatcherPriority.Normal, new Action(_app.Shutdown));
        }
    }
}
