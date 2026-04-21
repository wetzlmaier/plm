using System.ComponentModel;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Prozessmodul), typeof(Resources))]
    public class Prozessmodul : EntityWithBezeichnung
    {
        private Arbeitsplatzgruppe _arbeitsplatzgruppe;
        private long? _arbeitsplatzgruppeId;

        [LocalizedDisplayName(typeof(Prozessmodul), "Arbeitsplatzgruppe", typeof(Resources))]
        public Arbeitsplatzgruppe Arbeitsplatzgruppe
        {
            get { return _arbeitsplatzgruppe; }
            set
            {
                if (_arbeitsplatzgruppe == value)
                    return;

                var previousValue = _arbeitsplatzgruppe;
                _arbeitsplatzgruppe = value;
                FixupManyToOneProperty(previousValue, x=>x.Arbeitsplatzgruppe , x=>x.Prozessmodule);

                RaiseNavigationPropertyChanged(() => Arbeitsplatzgruppe);
            }
        }
        
        [Browsable(false)]
        public long? ArbeitsplatzgruppeId
        {
            get { return _arbeitsplatzgruppeId; }
            set
            {
                if (_arbeitsplatzgruppeId == value)
                    return;

                ChangeTracker.RecordOriginalValue(()=>ArbeitsplatzgruppeId, _arbeitsplatzgruppeId);

                _arbeitsplatzgruppeId = value;
                RaisePropertyChanged(()=>ArbeitsplatzgruppeId);
            }
        }
    }
}
