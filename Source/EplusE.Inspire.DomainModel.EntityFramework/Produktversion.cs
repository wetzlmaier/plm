using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Produktversion), typeof(Resources))]
    public class Produktversion : Entity
    {
        private int _nummer;
        private string _kommentar;
        private Produkt _produkt;
        private TrackableCollection<Anweisung> _anweisungen;
        private long _produktId;
        private TrackableCollection<Auspraegung> _auspraegungen;
        private TrackableCollection<Statusverlauf> _statusverlauf;
        private TrackableCollection<ProduktmerkmalZuordnung> _produktmerkmalZuordnungen;

        public Produktversion()
        {
            Anweisungen = new TrackableCollection<Anweisung>();
            Beschraenkungen = new TrackableCollection<Beschraenkung>();
            Auspraegungen = new TrackableCollection<Auspraegung>();
            Statusverlauf = new TrackableCollection<Statusverlauf>();
            ProduktmerkmalZuordnungen = new TrackableCollection<ProduktmerkmalZuordnung>();
        }

        [Range(FieldRange.MinPositive, FieldRange.MaxPositive, ErrorMessageResourceName = "ProduktversionNummerRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Produktversion), "Nummer", typeof(Resources))]
        public int Nummer
        {
            get { return _nummer; }
            set
            {
                if (_nummer == value)
                    return;

                _nummer = value;
                RaisePropertyChanged(() => Nummer);
            }
        }

        [Required(ErrorMessageResourceName = "ProduktversionKommentarRequired", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Produktversion), "Kommentar", typeof(Resources))]
        public string Kommentar
        {
            get { return _kommentar; }
            set
            {
                if (_kommentar == value)
                    return;

                _kommentar = value;
                RaisePropertyChanged(() => Kommentar);
            }
        }

        [LocalizedDisplayName(typeof(Produktversion), "Anweisungen", typeof(Resources))]
        public TrackableCollection<Anweisung> Anweisungen
        {
            get
            {
                return _anweisungen;
            }
            private set
            {
                if (Anweisungen == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Anweisungen != null)
                {
                    Anweisungen.CollectionChanged -= FixupAnweisungen;
                }

                _anweisungen = value;

                if (Anweisungen != null)
                {
                    Anweisungen.CollectionChanged += FixupAnweisungen;
                }

                RaiseNavigationPropertyChanged(() => Anweisungen);
            }
        }

        private void FixupAnweisungen(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Produktversion, Anweisung>(e, x => x.Anweisungen, x => x.Produktversion);
        }

        [LocalizedDisplayName(typeof(Produktversion), "Produkt", typeof(Resources))]
        public Produkt Produkt
        {
            get { return _produkt; }
            set
            {
                if (_produkt == value)
                    return;

                var previousValue = _produkt;
                _produkt = value;
                FixupManyToOneProperty(previousValue, x => x.Produkt, y => y.Produktversionen);

                RaiseNavigationPropertyChanged(() => Produkt);
            }
        }

        [Browsable(false)]
        public long ProduktId
        {
            get { return _produktId; }
            set
            {
                if (_produktId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => ProduktId, _produktId);

                _produktId = value;
                RaisePropertyChanged(() => ProduktId);
            }
        }

        private TrackableCollection<Beschraenkung> _beschraenkungen;

        [LocalizedDisplayName(typeof(Produktversion), "Beschraenkungen", typeof(Resources))]
        public TrackableCollection<Beschraenkung> Beschraenkungen
        {
            get { return _beschraenkungen; }
            private set
            {
                if (Beschraenkungen == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Beschraenkungen != null)
                {
                    Beschraenkungen.CollectionChanged -= FixupBeschraenkungen;
                }

                _beschraenkungen = value;

                if (Beschraenkungen != null)
                {
                    Beschraenkungen.CollectionChanged += FixupBeschraenkungen;
                }

                RaiseNavigationPropertyChanged(() => Beschraenkungen);
            }
        }

        private void FixupBeschraenkungen(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Produktversion, Beschraenkung>(e, x => x.Beschraenkungen, x => x.Produktversion);
        }

        [LocalizedDisplayName(typeof(Produktversion), "Auspraegungen", typeof(Resources))]
        public TrackableCollection<Auspraegung> Auspraegungen
        {
            get
            {
                return _auspraegungen;
            }
            private set
            {
                if (Auspraegungen == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Auspraegungen != null)
                {
                    Auspraegungen.CollectionChanged -= FixupAuspraegungen;
                }

                _auspraegungen = value;

                if (Auspraegungen != null)
                {
                    Auspraegungen.CollectionChanged += FixupAuspraegungen;
                }

                RaiseNavigationPropertyChanged(() => Auspraegungen);
            }
        }

        [LocalizedDisplayName(typeof(Produktversion), "Statusverlauf", typeof(Resources))]
        public TrackableCollection<Statusverlauf> Statusverlauf
        {
            get
            {
                return _statusverlauf;
            }
            private set
            {
                if (Statusverlauf == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Statusverlauf != null)
                {
                    Statusverlauf.CollectionChanged -= FixupStatusverlauf;
                }

                _statusverlauf = value;

                if (Statusverlauf != null)
                {
                    Statusverlauf.CollectionChanged += FixupStatusverlauf;
                }

                RaiseNavigationPropertyChanged(() => Statusverlauf);
            }
        }

        private void FixupStatusverlauf(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Produktversion, Statusverlauf>(e, x => x.Statusverlauf, y => y.Produktversion);
        }

        private void FixupAuspraegungen(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupManyToManyProperty<Produktversion, Auspraegung>(e, x => x.Auspraegungen, null);
        }

        [LocalizedDisplayName(typeof(Produktversion), "ProduktmerkmalZuordnungen", typeof(Resources))]
        public TrackableCollection<ProduktmerkmalZuordnung> ProduktmerkmalZuordnungen
        {
            get
            {
                return _produktmerkmalZuordnungen;
            }
            private set
            {
                if (ProduktmerkmalZuordnungen == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (ProduktmerkmalZuordnungen != null)
                {
                    ProduktmerkmalZuordnungen.CollectionChanged -= FixupProduktmerkmalZuordnungen;
                }

                _produktmerkmalZuordnungen = value;

                if (ProduktmerkmalZuordnungen != null)
                {
                    ProduktmerkmalZuordnungen.CollectionChanged += FixupProduktmerkmalZuordnungen;
                }

                RaiseNavigationPropertyChanged(() => ProduktmerkmalZuordnungen);
            }
        }

        private void FixupProduktmerkmalZuordnungen(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Produktversion, ProduktmerkmalZuordnung>(e, x => x.ProduktmerkmalZuordnungen, x => x.Produktversion);
        }

        public override string ToString()
        {
            return Nummer + ": " + (Kommentar ?? string.Empty);
        }
    }
}
