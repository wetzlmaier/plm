using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class AuspraegungEditDesignData : AuspraegungEditViewModel
    {
        public AuspraegungEditDesignData()
            : base(null, null)
        {
            Model = new Auspraegung { Bezeichnung = "Neue Ausprägung", Bestellcode = "Bestellcode"};
        }
    }
}
