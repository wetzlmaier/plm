using System.Collections.ObjectModel;
using System.Windows.Input;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class BeschraenkungEditDesignData : MasterDataEditDesignData<Beschraenkung>, IBeschraenkungEditViewModel
    {
        public BeschraenkungEditDesignData()
            : base(null)
        {
            ProduktversionId = 0;

            var g1 = new Merkmalsgruppe { Bezeichnung = "Software" };
            var m1 = new Produktmerkmal { Bezeichnung = "Merkmal1", Merkmalsgruppe = g1 };
            m1.Auspraegungen.Add(new Auspraegung { Bezeichnung = "Ausprägung1", Bestellcode = "A1" });
            m1.Auspraegungen.Add(new Auspraegung { Bezeichnung = "Ausprägung2", Bestellcode = "A2" });

            var g2 = new Merkmalsgruppe { Bezeichnung = "Hardware" };
            var m2 = new Produktmerkmal { Bezeichnung = "Merkmal2", Merkmalsgruppe = g2 };
            m2.Auspraegungen.Add(new Auspraegung { Bezeichnung = "Ausprägung3", Bestellcode = "A3" });
            m2.Auspraegungen.Add(new Auspraegung { Bezeichnung = "Ausprägung4", Bestellcode = "A4" });

            Produktmerkmale = new TrackableCollection<Produktmerkmal> { m1, m2 };
            Verknuepfungen = new ObservableCollection<EnumViewModel<int>>
                                 {
                                     new EnumViewModel<int> {Enum = BusinessLogic.Verknuepfung.DarfNicht}, 
                                     new EnumViewModel<int> {Enum = BusinessLogic.Verknuepfung.Muss}
                                 };
            Verknuepfung = Verknuepfungen[0];
        }

        public long ProduktversionId { get; set; }

        public TrackableCollection<Produktmerkmal> Produktmerkmale { get; private set; }

        public ICommand AddWennCommand { get; set; }

        public ICommand AddDannCommand { get; set; }

        public ObservableCollection<EnumViewModel<int>> Verknuepfungen { get; set; }

        public EnumViewModel<int> Verknuepfung { get; set; }
    }
}
