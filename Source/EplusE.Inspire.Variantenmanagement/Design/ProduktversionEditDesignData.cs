using System.Collections.ObjectModel;
using System.ComponentModel;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class ProduktversionEditDesignData : MasterDataEditDesignData<Produktversion>, IProduktversionEditViewModel
    {
        public ProduktversionEditDesignData()
            : base("ProduktversionEditDesignData")
        {
            ProduktmerkmalOrder = new SortDescription("Bezeichnung", ListSortDirection.Ascending);
            AvailableProduktmerkmale = new TrackableCollection<Produktmerkmal>
                                         {
                                             new Produktmerkmal {Bezeichnung = "Verfügbares Merkmal"},
                                             new Produktmerkmal {Bezeichnung = "Ausgewähltes Merkmal"}
                                         };

            SelectedProduktmerkmal = AvailableProduktmerkmale[1];
            SelectedProduktmerkmale = new TrackableCollection<Produktmerkmal> { AvailableProduktmerkmale[1] };

            AuspraegungOrder = new SortDescription("Bezeichnung", ListSortDirection.Ascending);
            AvailableAuspraegungen = new TrackableCollection<Auspraegung>
                                       {
                                           new Auspraegung {Bezeichnung = "Ausprägung1", Bestellcode = "A1"},
                                           new Auspraegung {Bezeichnung = "Ausprägung2", Bestellcode = "A2"}
                                       };

            SelectedAuspraegungen = new TrackableCollection<Auspraegung> { AvailableAuspraegungen[1] };

            AuspraegungColumns = new ObservableCollection<ColumnDescriptor>
                                                   {
                                           new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Bezeichnung),
                                       };


            ProduktmerkmalColumns = new ObservableCollection<ColumnDescriptor>
                                       {
                                           new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Bezeichnung),
                                           new LocalizedColumnDescriptor<Produktmerkmal>(x => x.Merkmalsgruppe, x => x.Merkmalsgruppe.Bezeichnung)
                                       };

            ProduktmerkmalZuordnung = new ProduktmerkmalZuordnungViewModel(null)
                                          {
                                              Model = new ProduktmerkmalZuordnung
                                                          {
                                                              Produktmerkmal = SelectedProduktmerkmal,
                                                              Optional = true,
                                                              Produktversion = new Produktversion()
                                                          }
                                          };

            BeschraenkungCollectionViewModel = new BeschraenkungCollectionViewModel(null, null, null);
            AnweisungCollectionViewModel = new AnweisungCollectionViewModel(null, null, null);
        }

        public TrackableCollection<Produktmerkmal> AvailableProduktmerkmale { get; set; }

        public TrackableCollection<Produktmerkmal> SelectedProduktmerkmale { get; set; }

        public ObservableCollection<ColumnDescriptor> ProduktmerkmalColumns { get; private set; }

        public Produktmerkmal SelectedProduktmerkmal { get; set; }

        public ProduktmerkmalZuordnungViewModel ProduktmerkmalZuordnung { get; private set; }

        public SortDescription ProduktmerkmalOrder { get; private set; }

        public IBeschraenkungCollectionViewModel BeschraenkungCollectionViewModel { get; private set; }

        public IAnweisungCollectionViewModel AnweisungCollectionViewModel { get; private set; }

        public TrackableCollection<Auspraegung> AvailableAuspraegungen { get; set; }

        public TrackableCollection<Auspraegung> SelectedAuspraegungen { get; set; }

        public ObservableCollection<ColumnDescriptor> AuspraegungColumns { get; private set; }

        public SortDescription AuspraegungOrder { get; private set; }
    }
}
