using System.ComponentModel;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class AnweisungstypCollectionDesignData : MasterDataCollectionDesignData<Anweisungstyp>, IAnweisungstypCollectionViewModel
    {
        public AnweisungstypCollectionDesignData()
            : base("AnweisungstypCollectionDesignData")
        {
            Columns.Add(new LocalizedColumnDescriptor<EntityWithBezeichnung>(x => x.Bezeichnung));

            Items.Add(new Anweisungstyp { Bezeichnung = "Prüfanweisung" });
            Items.Add(new Anweisungstyp { Bezeichnung = "Maschinenanweisung" });
            Items.Add(new Anweisungstyp { Bezeichnung = "Produktionsanweisung" });
            DefaultOrder = new SortDescription("Bezeichnung", ListSortDirection.Ascending);
        }
    }
}
