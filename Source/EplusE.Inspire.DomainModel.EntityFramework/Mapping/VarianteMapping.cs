using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class VarianteMapping : EntityMappingBase<Variante>
    {
        public VarianteMapping()
        {
            Property(x => x.Datum);

            HasMany(x => x.Bestellcodes);
            HasMany(x => x.Auspraegungen).WithMany();
            HasRequired(x => x.GenehmigtVon).WithMany();
            HasRequired(x => x.Produktversion).WithMany();
        }
    }
}
