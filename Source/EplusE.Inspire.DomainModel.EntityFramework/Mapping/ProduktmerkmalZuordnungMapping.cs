using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class ProduktmerkmalZuordnungMapping : EntityMappingBase<ProduktmerkmalZuordnung>
    {
        public ProduktmerkmalZuordnungMapping()
        {
            Property(x => x.Optional);
            Property(x => x.Reihenfolge);

            HasRequired(x => x.Produktversion).WithMany(y => y.ProduktmerkmalZuordnungen);
            HasRequired(x => x.Produktmerkmal);
        }
    }
}
