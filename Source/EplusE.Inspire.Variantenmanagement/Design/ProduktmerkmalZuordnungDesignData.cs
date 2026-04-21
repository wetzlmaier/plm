using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class ProduktmerkmalZuordnungDesignData : ProduktmerkmalZuordnungViewModel
    {
        public ProduktmerkmalZuordnungDesignData()
            : base(null)
        {
            Model = new ProduktmerkmalZuordnung {Optional = true};
        }
    }
}
