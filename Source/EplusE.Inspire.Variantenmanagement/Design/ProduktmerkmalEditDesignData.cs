using System.Windows;
using EplusE.Inspire.Common.Drawing;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.Design;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class ProduktmerkmalEditDesignData : MasterDataEditDesignData<Produktmerkmal>, IProduktmerkmalEditViewModel
    {
        public ProduktmerkmalEditDesignData()
            : base("ProduktmerkmalEditDesignData")
        {
            Model = new Produktmerkmal { Bezeichnung = "Beispiel", Merkmalsgruppe = new Merkmalsgruppe { Bezeichnung = "Merkmalsgruppe" } };

            Merkmalsgruppen = new TrackableCollection<Merkmalsgruppe> { new Merkmalsgruppe { Bezeichnung = "Löten" } };

            AddMerkmalsgruppeCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(AddMerkmalsgruppe));
            AddMerkmalsgruppeCommand.ImageSize = ImageSize.Size16X16;
            AddMerkmalsgruppeCommand.TextVisibility = Visibility.Hidden;

            EditViewModel = new ModalDialogViewModelDesignData
            {
                CancelCommand = CommonCommands.CreateCancelCommand(new RelayCommand(Dummy)),
                OkCommand = CommonCommands.CreateOkCommand(new RelayCommand(Dummy)),
                Content = new MerkmalsgruppeEditDesignData(),
                Icon = AddMerkmalsgruppeCommand.ImageSource,
                Title = AddMerkmalsgruppeCommand.DisplayName
            };

            Merkmalsgruppe=new Merkmalsgruppe {Bezeichnung = "Ausgewählt"};
            AuspraegungCollectionViewModel = new AuspraegungCollectionViewModel(null, null, null);
        }

        private void Dummy()
        {
        }

        private void AddMerkmalsgruppe()
        {
        }

        public Merkmalsgruppe Merkmalsgruppe { get; set; }

        public TrackableCollection<Merkmalsgruppe> Merkmalsgruppen { get; set; }

        public ICommandViewModel AddMerkmalsgruppeCommand { get;  private set; }

        public IModalDialogViewModel EditViewModel { get; private set; }

        public IAuspraegungCollectionViewModel AuspraegungCollectionViewModel { get; private set; }
    }
}
