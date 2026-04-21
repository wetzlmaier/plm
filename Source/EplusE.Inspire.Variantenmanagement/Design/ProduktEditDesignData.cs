using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class ProduktEditDesignData : MasterDataEditDesignData<Produkt>, IProduktEditViewModel
    {
        public ProduktEditDesignData()
            : base("Produkt")
        {
            AddProduktgruppeCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(Dummy));
            Produktgruppe = new Produktgruppe { Bezeichnung = "Produktgruppe" };
            Produktgruppen = new TrackableCollection<Produktgruppe> {Produktgruppe};

            EditViewModel = new ModalDialogViewModel();
        }

        private void Dummy()
        {
        }

        public ICommandViewModel AddProduktgruppeCommand { get; set; }

        public TrackableCollection<Produktgruppe> Produktgruppen { get; set; }

        public IModalDialogViewModel EditViewModel { get; private set; }

        public Produktgruppe Produktgruppe
        {
            get;
            set;
        }
    }
}
