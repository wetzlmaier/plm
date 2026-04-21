using System.Data.Entity.ModelConfiguration;

namespace EplusE.Inspire.DomainModel.Mapping
{
    public abstract class EntityMappingBase<T> : EntityTypeConfiguration<T> where T : Entity
    {
        protected EntityMappingBase()
        {
            HasKey(x => x.Id);
            Ignore(x => x.Error);
            Ignore(x => x.IsValid);
        }
    }
}
