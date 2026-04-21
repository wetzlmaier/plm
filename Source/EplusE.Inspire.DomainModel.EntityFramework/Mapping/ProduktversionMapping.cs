using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class ProduktversionMapping : EntityMappingBase<Produktversion>
    {
        public ProduktversionMapping()
        {
            Property(x => x.Nummer);
            Property(x => x.Kommentar);

            HasRequired(x => x.Produkt);
            HasMany(x => x.Auspraegungen).WithMany();
            HasMany(x => x.ProduktmerkmalZuordnungen).WithRequired(x => x.Produktversion);
        }
    }
}
