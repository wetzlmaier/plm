namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class AnweisungMapping : EntityWithBezeichnungMapping<Anweisung>
    {
        public AnweisungMapping()
        {
            Property(x => x.Kosten);
            Property(x => x.Text);
            Property(x => x.Dauer);

            HasRequired(x => x.Anweisungstyp).WithMany();
        }
    }
}
