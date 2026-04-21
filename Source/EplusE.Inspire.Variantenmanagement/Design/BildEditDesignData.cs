using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class BildEditDesignData : BildEditViewModel
    {
        public BildEditDesignData()
            : base(null, null)
        {
            Model = new Bild { Bezeichnung = "Neues Bild" };
        }
    }
}
