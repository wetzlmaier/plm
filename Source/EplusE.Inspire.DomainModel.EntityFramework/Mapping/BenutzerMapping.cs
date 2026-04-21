using EplusE.Inspire.DomainModel.Mapping;

namespace EplusE.Inspire.DomainModel.EntityFramework.Mapping
{
    public class BenutzerMapping : EntityMappingBase<Benutzer>
    {
        public BenutzerMapping()
        {
            Property(x => x.Name);
            Property(x => x.Passwort);
            Property(x => x.Gesperrt);
        }
    }
}
