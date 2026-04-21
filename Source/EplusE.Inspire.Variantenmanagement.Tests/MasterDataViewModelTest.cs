using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using EplusE.Inspire.BusinessLogic;
using EplusE.Inspire.BusinessLogic.Tests;
using EplusE.Inspire.Common;
using EplusE.Inspire.Common.Windows.Media.Imaging;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Service;
using EplusE.Inspire.Mvvm.Tests;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using IMessageService = EplusE.Inspire.Mvvm.Service.IMessageService;

namespace EplusE.Inspire.Variantenmanagement.Tests
{
    /// <summary>
    /// Summary description for UnitTest1
    /// </summary>
    [TestClass]
    public class MasterDataViewModelTest
    {
        public MasterDataViewModelTest()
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
            RepositoryManager.Instance = new TestRepositoryFactory();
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

        [TestMethod]
        public void TestAnweisungstyp()
        {
            var entityEditViewModel = new AnweisungstypEditViewModel(_messageService);
            var viewModel = new AnweisungstypCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Anweisungstyp>(_businessService, entityEditViewModel, viewModel).ExecuteTest(null);
        }

        [TestMethod]
        public void TestArbeitsplatzgruppe()
        {
            var entityEditViewModel = new ArbeitsplatzgruppeEditViewModel(_messageService);
            var viewModel = new ArbeitsplatzgruppeCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Arbeitsplatzgruppe>(_businessService, entityEditViewModel, viewModel).ExecuteTest(null);
        }

        [TestMethod]
        public void TestBaugruppe()
        {
            var entityEditViewModel = new BaugruppeEditViewModel(_messageService);
            var viewModel = new BaugruppeCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Baugruppe>(_businessService, entityEditViewModel, viewModel).ExecuteTest(null);
        }

        [TestMethod]
        public void TestBild()
        {
            IFileDialogService fileDialogService = new MockFileDialogService();
            var entityEditViewModel = new BildEditViewModel(_messageService, fileDialogService);
            var viewModel = new BildCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Bild>(_businessService, entityEditViewModel, viewModel).ExecuteTest(
                delegate(Bild entity)
                {
                    entity.Image = BitmapSourceHelper.LoadBitmap(new Bitmap(10, 10));
                }
            );
        }

        [TestMethod]
        public void TestMerkmalsgruppe()
        {
            var entityEditViewModel = new MerkmalsgruppeEditViewModel(_messageService);
            var viewModel = new MerkmalsgruppeCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Merkmalsgruppe>(_businessService, entityEditViewModel, viewModel).ExecuteTest(null);
        }

        [TestMethod]
        public void TestProduktgruppe()
        {
            var entityEditViewModel = new ProduktgruppeEditViewModel(_messageService);
            var viewModel = new ProduktgruppeCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Produktgruppe>(_businessService, entityEditViewModel, viewModel).ExecuteTest(null);
        }

        [TestMethod]
        public void TestProduktmerkmal()
        {
            IFileDialogService fileDialogService = new MockFileDialogService();
            var entityEditViewModel = new ProduktmerkmalEditViewModel(_businessService, new MerkmalsgruppeEditViewModel(_messageService), 
                                                                      new AuspraegungEditViewModel(_messageService, fileDialogService), _messageService)
                                          {
                                              AuspraegungCollectionViewModel = new AuspraegungCollectionViewModel(_businessService, _messageService,
                                                                                     new AuspraegungEditViewModel(_messageService, fileDialogService))
                                          };
            var viewModel = new ProduktmerkmalCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Produktmerkmal>(_businessService, entityEditViewModel, viewModel).ExecuteTest(
                delegate(Produktmerkmal entity)
                    {
                        entity.Laenge = 2;
                    entity.Merkmalsgruppe = new Merkmalsgruppe { Bezeichnung = Guid.NewGuid().ToString() };
                    entity.Auspraegungen.Add(EntityCreator.CreateAuspraegung(_businessService, entity));
                }
            );
        }

        [TestMethod]
        public void TestProzessmodul()
        {
            var entityEditViewModel = new ProzessmodulEditViewModel(_businessService, new ArbeitsplatzgruppeEditViewModel(_messageService), _messageService);
            var viewModel = new ProzessmodulCollectionViewModel(_businessService, _messageService, entityEditViewModel);
            new EntityWithBezeichnungTest<Prozessmodul>(_businessService, entityEditViewModel, viewModel).ExecuteTest(null);

            entityEditViewModel.Model.Arbeitsplatzgruppe = new Arbeitsplatzgruppe();
            entityEditViewModel.Model.Arbeitsplatzgruppe = null;

            // check the null surrogate
            Assert.AreEqual(Properties.Resources.Null_DisplayName, entityEditViewModel.Arbeitsplatzgruppe.Bezeichnung);
        }

        private class EntityWithBezeichnungTest<T> where T : EntityWithBezeichnung, new()
        {
            private readonly IBusinessService _businessService;
            private readonly IMasterDataCollectionViewModel<T> _viewModel;
            private readonly IMasterDataEditViewModel<T> _entityEditViewModel;
            private T _entity;
            private string _bezeichnung;
            private Action<T> _entityInitializer;

            public EntityWithBezeichnungTest(IBusinessService businessService, IMasterDataEditViewModel<T> entityEditViewModel, IMasterDataCollectionViewModel<T> viewModel)
            {
                _businessService = businessService;
                _entityEditViewModel = entityEditViewModel;

                _viewModel = viewModel;
            }

            public void ExecuteTest(Action<T> entityInitializer)
            {
                // create data
                _entity = _businessService.Crud<T>().Create();
                if (entityInitializer != null)
                    entityInitializer.Invoke(_entity);
                _entity.Bezeichnung = Guid.NewGuid().ToString();
                _businessService.Crud<T>().Save(_entity);

                _entity = _businessService.Crud<T>().Create();
                if (entityInitializer != null)
                    entityInitializer.Invoke(_entity);
                _entity.Bezeichnung = Guid.NewGuid().ToString();
                _businessService.Crud<T>().Save(_entity);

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
                Assert.AreEqual(_businessService.Crud<T>().LoadAll().Count, _viewModel.Items.Count);

                // create another entity
                _entity = _businessService.Crud<T>().Create();
                if (entityInitializer != null)
                    entityInitializer.Invoke(_entity);
                _entity.Bezeichnung = Guid.NewGuid().ToString();
                _businessService.Crud<T>().Save(_entity);
                // number of items in the ViewModel does not change
                Assert.AreEqual(_businessService.Crud<T>().LoadAll().Count, _viewModel.Items.Count + 1);

                // refresh the ViewModel
                refreshCommand.Command.Execute(null);
                // check if the number of item has been refreshed
                Assert.AreEqual(_businessService.Crud<T>().LoadAll().Count, _viewModel.Items.Count);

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

                // remove the selected item
                /*_entity = _viewModel.SelectedItem;
                count = _viewModel.Items.Count;
                removeCommand.Command.Execute(null);
                Assert.AreEqual(count-1,_businessService.Crud<T>().LoadAll().Count);

                Assert.IsNull(_viewModel.SelectedItem);
                Assert.IsFalse(_viewModel.Items.Contains(_entity));
                Assert.IsFalse(_businessService.Crud<T>().LoadAll().Contains(_entity));*/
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
}
