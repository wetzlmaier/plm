using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BaumknotenMapping : EntityMappingBase<Baumknoten>
    {
        public BaumknotenMapping()
        {
            HasOptional(x => x.Prozessmodul);
            HasOptional(x => x.Produktversion);
            HasOptional(x => x.Produkt);
            HasOptional(x => x.Auspraegung);
            HasOptional(x => x.Produktmerkmal);
            HasOptional(x => x.ElternKnoten).WithMany(y => y.KindKnoten);
            HasOptional(x => x.BauteilVerwendung);
            HasOptional(x => x.BaugruppeVerwendung);

            HasMany(x => x.KindKnoten).WithOptional(y => y.ElternKnoten);
        }
    }
}
