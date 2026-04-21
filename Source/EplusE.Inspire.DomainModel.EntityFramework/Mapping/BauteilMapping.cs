namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BauteilMapping : EntityWithBezeichnungMapping<Bauteil>
    {
        public BauteilMapping()
        {
            Property(x => x.Einzelpreis);
            Property(x => x.SyncId);
        }
    }
}
