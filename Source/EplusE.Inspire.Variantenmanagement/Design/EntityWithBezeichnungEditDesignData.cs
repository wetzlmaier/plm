using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class EntityWithBezeichnungEditDesignData<T> : MasterDataEditDesignData<T> where T : EntityWithBezeichnung, new()
    {
        public EntityWithBezeichnungEditDesignData()
            : base("EntityWithBezeichnungEditDesignData")
        {
            Model = new T { Bezeichnung = "Beispiel" };
        }
    }
}
