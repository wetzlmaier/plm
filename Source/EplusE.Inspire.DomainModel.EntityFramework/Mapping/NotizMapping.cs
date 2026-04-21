namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class NotizMapping : EntityWithBezeichnungMapping<Notiz>
    {
        public NotizMapping()
        {
            Property(x => x.Text);

            HasRequired(x => x.Anweisung).WithMany(a => a.Notizen);
        }
    }
}
