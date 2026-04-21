using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BauteilVerwendungMapping : EntityMappingBase<BauteilVerwendung>
    {
        public BauteilVerwendungMapping()
        {
            Property(x => x.Menge);
            Property(x => x.Regel);

            HasRequired(x => x.Bauteil);
            HasRequired(x => x.Prozessmodul);
        }
    }
}
