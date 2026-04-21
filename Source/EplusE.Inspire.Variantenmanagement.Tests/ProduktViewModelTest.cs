using System;
using System.ComponentModel;
using System.Linq;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.BusinessLogic.Tests;
using EplusE.Inspire.Common;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.Tests;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EplusE.Inspire.Variantenmanagement.Tests
{
    /// <summary>
    /// Summary description for ProduktViewModelTest
    /// </summary>
    [TestClass]
    public class ProduktViewModelTest
    {
        public ProduktViewModelTest()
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
        [TestInitialize]
        public void MyTestInitialize()
        {
            _businessService = new BusinessService();
            _messageService = new MockMessageService();
        }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        private IBusinessService _businessService;
        private IMessageService _messageService;
        private Produkt _entity;
        private string _bezeichnung;
        private ProduktEditViewModel _entityEditViewModel;
        private ProduktCollectionViewModel _viewModel;
        private Action<Produkt> _entityInitializer;

        [TestMethod]
        public void TestProdukt()
        {
            RepositoryManager.Instance = new TestRepositoryFactory();

            _entityEditViewModel = new ProduktEditViewModel(_businessService, new ProduktgruppeEditViewModel(_messageService), _messageService);
            _viewModel = new ProduktCollectionViewModel(_businessService, _messageService, _entityEditViewModel);

            var entityInitializer = new Action<Produkt>(
                delegate(Produkt entity)
                {
                    entity.Produktgruppe = EntityCreator.CreateProduktgruppe(_businessService);
                    entity.Nummer = Guid.NewGuid().ToString();
                    // the Create<Produkt> method does not create a Produktversion
                    if (entity.Produktversionen.Count == 0)
                    {
                        var version = _businessService.Crud<Produktversion>().Create();
                        entity.Produktversionen.Add(version);
                        version.Nummer = 1;
                        version.Kommentar = "Initialversion";
                    }
                    var produktmerkmal = EntityCreator.CreateProduktmerkmal(_businessService);
                    entity.Produktversionen[0].ProduktmerkmalZuordnungen.Add(new ProduktmerkmalZuordnung
                                                                                 {
                                                                                     ProduktmerkmalId = produktmerkmal.Id
                                                                                 });
                    entity.Produktversionen[0].Auspraegungen.Add(produktmerkmal.Auspraegungen[0]);
                });

            // create data
            _entity = _businessService.Crud<Produkt>().Create();
            entityInitializer.Invoke(_entity);
            _entity.Bezeichnung = Guid.NewGuid().ToString();
            _businessService.Crud<Produktversion>().Save(_entity.Produktversionen[0]);

            _entity = _businessService.Crud<Produkt>().Create();
            entityInitializer.Invoke(_entity);
            _entity.Bezeichnung = Guid.NewGuid().ToString();
            _businessService.Crud<Produktversion>().Save(_entity.Produktversionen[0]);

            ICommandViewModel addCommand = (from cmd in _viewModel.Commands
                                            where
                                                cmd.DisplayName ==
                                                Controls.Properties.Resources.CommonCommands_AddNewDisplayName
                                            select cmd).Single();
            ICommandViewModel refreshCommand = (from cmd in _viewModel.Commands
                                                where
                                                    cmd.DisplayName ==
                                                    Controls.Properties.Resources.CommonCommands_RefreshDisplayName
                                                select cmd).Single();
            ICommandViewModel editCommand = (from cmd in _viewModel.Commands
                                             where
                                                 cmd.DisplayName ==
                                                 Controls.Properties.Resources.CommonCommands_EditDisplayName
                                             select cmd).Single();
            ICommandViewModel deleteCommand = (from cmd in _viewModel.Commands
                                               where
                                                   cmd.DisplayName ==
                                                   Controls.Properties.Resources.CommonCommands_DeleteDisplayName
                                               select cmd).Single();

            // one or more columns for ListView
            Assert.IsTrue(_viewModel.Columns.Count > 0);
            // check CanExecute for no selected item
            Assert.IsTrue(addCommand.Command.CanExecute(null));
            Assert.IsTrue(refreshCommand.Command.CanExecute(null));
            Assert.IsFalse(editCommand.Command.CanExecute(null));
            Assert.IsFalse(deleteCommand.Command.CanExecute(null));

            // show all availably items
            Assert.AreEqual(_businessService.Crud<Produkt>().LoadAll().Count, _viewModel.Items.Count);

            // create another entity
            _entity = _businessService.Crud<Produkt>().Create();
            entityInitializer.Invoke(_entity);
            _entity.Bezeichnung = Guid.NewGuid().ToString();
            _businessService.Crud<Produkt>().Save(_entity);
            // number of items in the ViewModel does not change
            Assert.AreEqual(_businessService.Crud<Produkt>().LoadAll().Count, _viewModel.Items.Count + 1);

            // refresh the ViewModel
            refreshCommand.Command.Execute(null);
            // check if the number of item has been refreshed
            Assert.AreEqual(_businessService.Crud<Produkt>().LoadAll().Count, _viewModel.Items.Count);

            // select an entity
            _viewModel.SelectedItem = _entity;
            // check CanExecute for a selected item
            Assert.IsTrue(editCommand.Command.CanExecute(null));
            Assert.IsTrue(deleteCommand.Command.CanExecute(null));

            // edit one item
            _viewModel.EditViewModel.IsOpen = false;
            _viewModel.EditViewModel.PropertyChanged += TestEditCancel;
            editCommand.Command.Execute(null);
            _viewModel.EditViewModel.PropertyChanged -= TestEditCancel;

            // edit with cancel
            _viewModel.EditViewModel.IsOpen = false;
            _viewModel.EditViewModel.PropertyChanged += TestEditOk;
            editCommand.Command.Execute(null);
            //Assert.IsTrue(EntityEquals(_viewModel.SelectedItem, _entity));
            // check, if the changed properties have been saved
            Assert.AreEqual(_bezeichnung, _viewModel.SelectedItem.Bezeichnung);
            _viewModel.EditViewModel.PropertyChanged -= TestEditOk;

            // add an item
            int count = _viewModel.Items.Count;
            _viewModel.EditViewModel.IsOpen = false;
            _viewModel.EditViewModel.PropertyChanged += TestEditOk;
            _entityInitializer = entityInitializer;
            addCommand.Command.Execute(null);
            // the item has been added
            Assert.AreEqual(count + 1, _viewModel.Items.Count);
            _viewModel.EditViewModel.PropertyChanged -= TestEditOk;
            _entityInitializer = null;

            // add with cancel
            _viewModel.EditViewModel.IsOpen = false;
            _viewModel.EditViewModel.PropertyChanged += TestAddOk;
            _entityInitializer = entityInitializer;
            addCommand.Command.Execute(null);
            Assert.IsFalse(EqualityHelper.EntityEquals(_viewModel.SelectedItem, _entity));
            // check, if the changed properties have been saved
            Assert.AreEqual(_bezeichnung, _viewModel.SelectedItem.Bezeichnung);
            _viewModel.EditViewModel.PropertyChanged -= TestAddOk;
            _entityInitializer = null;
        }

        private void TestEditCancel(object sender, PropertyChangedEventArgs e)
        {
            var viewModel = (IModalDialogViewModel)sender;

            if (viewModel.IsOpen && e.PropertyName == "IsOpen")
            {
                // show a clone of the entity
                Assert.AreNotSame(_entityEditViewModel.Model, _entity);
                // check, if all properties have been cloned

                _entityEditViewModel.Model.Bezeichnung = Guid.NewGuid().ToString();
                Assert.IsFalse(EqualityHelper.EntityEquals(_entityEditViewModel.Model, _entity));
                Assert.IsTrue(_viewModel.EditViewModel.OkCommand.Command.CanExecute(null));
                Assert.IsTrue(_viewModel.EditViewModel.CancelCommand.Command.CanExecute(null));

                // cancel the edit operation
                _viewModel.EditViewModel.CancelCommand.Command.Execute(null);
                Assert.IsTrue(EqualityHelper.EntityEquals(_viewModel.SelectedItem, _entity));
            }
        }

        private void TestEditOk(object sender, PropertyChangedEventArgs e)
        {
            var viewModel = (IModalDialogViewModel)sender;

            if (viewModel.IsOpen && e.PropertyName == "IsOpen")
            {
                _bezeichnung = Guid.NewGuid().ToString();
                _entityEditViewModel.Model.Bezeichnung = _bezeichnung;
                Assert.IsFalse(EqualityHelper.EntityEquals(_entityEditViewModel.Model, _entity));

                if (_entityInitializer != null)
                    _entityInitializer.Invoke(_entityEditViewModel.Model);

                Assert.IsTrue(_viewModel.EditViewModel.OkCommand.Command.CanExecute(null));
                Assert.IsTrue(_viewModel.EditViewModel.CancelCommand.Command.CanExecute(null));

                // accept the edit operation
                _viewModel.EditViewModel.OkCommand.Command.Execute(null);
            }
        }

        private void TestAddOk(object sender, PropertyChangedEventArgs e)
        {
            var viewModel = (IModalDialogViewModel)sender;

            if (viewModel.IsOpen && e.PropertyName == "IsOpen")
            {
                Assert.IsNull(_entityEditViewModel.Model.Bezeichnung);
                _bezeichnung = Guid.NewGuid().ToString();
                _entityEditViewModel.Model.Bezeichnung = _bezeichnung;

                Assert.IsFalse(EqualityHelper.EntityEquals(_entityEditViewModel.Model, _entity));

                if (_entityInitializer != null)
                    _entityInitializer.Invoke(_entityEditViewModel.Model);

                Assert.IsTrue(_viewModel.EditViewModel.OkCommand.Command.CanExecute(null));
                Assert.IsTrue(_viewModel.EditViewModel.CancelCommand.Command.CanExecute(null));

                // accept the edit operation
                _viewModel.EditViewModel.OkCommand.Command.Execute(null);
            }
        }
    }
}
