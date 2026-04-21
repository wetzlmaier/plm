using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BaugruppeVerwendungMapping:EntityMappingBase<BaugruppeVerwendung>
    {
        public BaugruppeVerwendungMapping()
        {
            Property(x => x.Regel);

            HasRequired(x => x.Baugruppe);
            HasRequired(x => x.Prozessmodul);
        }
    }
}
