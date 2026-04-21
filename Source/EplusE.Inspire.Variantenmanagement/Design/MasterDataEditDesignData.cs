using EplusE.Inspire.DomainModel;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal abstract class MasterDataEditDesignData<T> : MasterDataEditViewModel<T> where T : Entity
    {
        protected MasterDataEditDesignData(string displayName)
            : base(displayName, null)
        {
        }
    }
}
