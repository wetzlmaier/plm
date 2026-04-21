namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BestellcodeMapping : EntityWithBezeichnungMapping<Bestellcode>
    {
        public BestellcodeMapping()
        {
            HasRequired(x => x.Variante).WithMany(y => y.Bestellcodes);
        }
    }
}
