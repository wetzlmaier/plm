using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BeschraenkungMapping : EntityMappingBase<Beschraenkung>
    {
        public BeschraenkungMapping()
        {
            Property(x => x.Wenn);
            Property(x => x.Dann);

            HasRequired(x => x.Produktversion);
        }
    }
}
