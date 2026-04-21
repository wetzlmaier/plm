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
    internal class ProzessmodulEditDesignData : MasterDataEditDesignData<Prozessmodul>, IProzessmodulEditViewModel
    {
        public ProzessmodulEditDesignData()
            : base("ProzessmodulEditDesignData")
        {
            Model = new Prozessmodul { Bezeichnung = "Beispiel", Arbeitsplatzgruppe = new Arbeitsplatzgruppe { Bezeichnung = "Arbeitsplatzgruppe" } };

            Arbeitsplatzgruppen = new TrackableCollection<Arbeitsplatzgruppe> { new Arbeitsplatzgruppe { Bezeichnung = "Löten" } };

            AddArbeitsplatzgruppeCommand = CommonCommands.CreateAddNewCommand(new RelayCommand(AddArbeitsplatzgruppe));
            AddArbeitsplatzgruppeCommand.ImageSize = ImageSize.Size16X16;
            AddArbeitsplatzgruppeCommand.TextVisibility = Visibility.Hidden;

            EditViewModel = new ModalDialogViewModelDesignData
            {
                CancelCommand = CommonCommands.CreateCancelCommand(new RelayCommand(Dummy)),
                OkCommand = CommonCommands.CreateOkCommand(new RelayCommand(Dummy)),
                Content = new ArbeitsplatzgruppeEditDesignData(),
                Icon = AddArbeitsplatzgruppeCommand.ImageSource,
                Title = AddArbeitsplatzgruppeCommand.DisplayName
            };

            Arbeitsplatzgruppe=new Arbeitsplatzgruppe {Bezeichnung = "Ausgewählt"};
        }

        private void Dummy()
        {
        }

        private void AddArbeitsplatzgruppe()
        {
        }

        public Arbeitsplatzgruppe Arbeitsplatzgruppe { get; set; }

        public TrackableCollection<Arbeitsplatzgruppe> Arbeitsplatzgruppen { get; set; }

        public ICommandViewModel AddArbeitsplatzgruppeCommand { get;  private set; }

        public IModalDialogViewModel EditViewModel { get; private set; }
    }
}
