namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BildMapping:EntityWithBezeichnungMapping<Bild>
    {
        public BildMapping()
        {
            Property(p => p.Daten);
        }
    }
}
