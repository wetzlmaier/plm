using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public abstract class EntityWithBezeichnungMapping<T> : EntityMappingBase<T> where T : EntityWithBezeichnung
    {
        protected EntityWithBezeichnungMapping()
        {
            Property(x => x.Bezeichnung);
        }
    }
}
