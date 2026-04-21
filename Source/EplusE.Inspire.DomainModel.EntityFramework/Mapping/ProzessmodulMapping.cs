namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class ProzessmodulMapping : EntityWithBezeichnungMapping<Prozessmodul>
    {
        public ProzessmodulMapping()
        {
            HasOptional(x => x.Arbeitsplatzgruppe).WithMany(y => y.Prozessmodule);
        }
    }
}
