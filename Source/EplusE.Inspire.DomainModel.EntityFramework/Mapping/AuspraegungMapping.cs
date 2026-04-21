namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class AuspraegungMapping : EntityWithBezeichnungMapping<Auspraegung>
    {
        public AuspraegungMapping()
        {
            Property(x => x.Daten);

            HasRequired(x => x.Produktmerkmal).WithMany();
        }
    }
}
