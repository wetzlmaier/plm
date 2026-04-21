using System.Collections.Specialized;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Arbeitsplatzgruppe), typeof(Resources))]
    public class Arbeitsplatzgruppe : EntityWithBezeichnung
    {
        private TrackableCollection<Prozessmodul> _prozessmodule;

        public Arbeitsplatzgruppe()
        {
            Prozessmodule = new TrackableCollection<Prozessmodul>();
        }

        [LocalizedDisplayName(typeof(Arbeitsplatzgruppe), "Prozessmodule", typeof(Resources))]
        public TrackableCollection<Prozessmodul> Prozessmodule
        {
            get
            {
                return _prozessmodule;
            }
            private set
            {
                if (Prozessmodule == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Prozessmodule != null)
                {
                    Prozessmodule.CollectionChanged -= FixupProzessmodule;
                }

                _prozessmodule = value;

                if (Prozessmodule != null)
                {
                    Prozessmodule.CollectionChanged += FixupProzessmodule;
                }

                RaiseNavigationPropertyChanged(()=>Prozessmodule);
            }
        }

        private void FixupProzessmodule(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Arbeitsplatzgruppe, Prozessmodul>(e, x=>x.Prozessmodule, x=>x.Arbeitsplatzgruppe);
        }
    }
}
