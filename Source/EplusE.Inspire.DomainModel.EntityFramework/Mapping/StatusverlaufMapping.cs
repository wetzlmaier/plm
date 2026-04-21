using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class StatusverlaufMapping : EntityMappingBase<Statusverlauf>
    {
        public StatusverlaufMapping()
        {
            Property(x => x.Kommentar);
            Property(x => x.Datum);

            HasRequired(x => x.Produktversion).WithMany(y => y.Statusverlauf);
            HasRequired(x => x.Benutzer).WithMany();
            HasRequired(x => x.Status).WithMany();
        }
    }
}
