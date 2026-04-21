using System.Collections.Specialized;
using System.ComponentModel;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Baumknoten), typeof(Resources))]
    public class Baumknoten : Entity
    {
        private Prozessmodul _prozessmodul;
        private Produktversion _produktversion;
        private Produkt _produkt;
        private Auspraegung _auspraegung;
        private Produktmerkmal _produktmerkmal;
        private Baumknoten _elternKnoten;
        private BauteilVerwendung _bauteilVerwendung;
        private BaugruppeVerwendung _baugruppeVerwendung;
        private TrackableCollection<Baumknoten> _kindKnoten;
        private long? _produktversionId;
        private long? _prozessmodulId;
        private long? _produktId;
        private long? _auspraegungId;
        private long? _produktmerkmalId;
        private long? _elternKnotenId;
        private long? _baugruppeVerwendungId;
        private long? _bauteilVerwendungId;

        public Baumknoten()
        {
            KindKnoten = new TrackableCollection<Baumknoten>();
        }

        [LocalizedDisplayName(typeof(Baumknoten), "Prozessmodul", typeof(Resources))]
        public Prozessmodul Prozessmodul
        {
            get { return _prozessmodul; }
            set
            {
                if (_prozessmodul == value)
                    return;

                var previousValue = _prozessmodul;
                _prozessmodul = value;
                FixupManyToOneProperty<Baumknoten, Prozessmodul>(previousValue, x => x.Prozessmodul, null);

                RaiseNavigationPropertyChanged(() => Prozessmodul);
            }
        }

        [Browsable(false)]
        public long? ProzessmodulId
        {
            get { return _prozessmodulId; }
            set
            {
                if (_prozessmodulId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => ProzessmodulId, _prozessmodulId);

                _prozessmodulId = value;
                RaisePropertyChanged(() => ProzessmodulId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "Produktversion", typeof(Resources))]
        public Produktversion Produktversion
        {
            get { return _produktversion; }
            set
            {
                if (_produktversion == value)
                    return;

                var previousValue = _produktversion;
                _produktversion = value;
                FixupManyToOneProperty<Baumknoten, Produktversion>(previousValue, x => x.Produktversion, null); 
                
                RaiseNavigationPropertyChanged(() => Produktversion);
            }
        }

        [Browsable(false)]
        public long? ProduktversionId
        {
            get { return _produktversionId; }
            set
            {
                if (_produktversionId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => ProduktversionId, _produktversionId);

                _produktversionId = value;
                RaisePropertyChanged(() => ProduktversionId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "Produkt", typeof(Resources))]
        public Produkt Produkt
        {
            get { return _produkt; }
            set
            {
                if (_produkt == value)
                    return;

                var previousValue = _produkt;
                _produkt = value;
                FixupManyToOneProperty<Baumknoten, Produkt>(previousValue, x => x.Produkt, null);

                RaiseNavigationPropertyChanged(() => Produkt);
            }
        }

        [Browsable(false)]
        public long? ProduktId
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

        [LocalizedDisplayName(typeof(Baumknoten), "Produktmerkmal", typeof(Resources))]
        public Produktmerkmal Produktmerkmal
        {
            get { return _produktmerkmal; }
            set
            {
                if (_produktmerkmal == value)
                    return;

                var previousValue = _produktmerkmal;
                _produktmerkmal = value;
                FixupManyToOneProperty<Baumknoten, Produktmerkmal>(previousValue, x => x.Produktmerkmal, null);

                RaiseNavigationPropertyChanged(() => Produktmerkmal);
            }
        }

        [Browsable(false)]
        public long? ProduktmerkmalId
        {
            get { return _produktmerkmalId; }
            set
            {
                if (_produktmerkmalId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => ProduktmerkmalId, _produktmerkmalId);

                _produktmerkmalId = value;
                RaisePropertyChanged(() => ProduktmerkmalId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "Auspraegung", typeof(Resources))]
        public Auspraegung Auspraegung
        {
            get { return _auspraegung; }
            set
            {
                if (_auspraegung == value)
                    return;

                var previousValue = _auspraegung;
                _auspraegung = value;
                FixupManyToOneProperty<Baumknoten, Auspraegung>(previousValue, x => x.Auspraegung, null);

                RaiseNavigationPropertyChanged(() => Auspraegung);
            }
        }

        [Browsable(false)]
        public long? AuspraegungId
        {
            get { return _auspraegungId; }
            set
            {
                if (_auspraegungId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => AuspraegungId, _auspraegungId);

                _auspraegungId = value;
                RaisePropertyChanged(() => AuspraegungId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "ElternKnoten", typeof(Resources))]
        public Baumknoten ElternKnoten
        {
            get { return _elternKnoten; }
            set
            {
                if (_elternKnoten == value)
                    return;

                var previousValue = _elternKnoten;
                _elternKnoten = value;
                FixupManyToOneProperty(previousValue, x => x.ElternKnoten, x => x.KindKnoten);

                RaiseNavigationPropertyChanged(() => ElternKnoten);
            }
        }

        [Browsable(false)]
        public long? ElternKnotenId
        {
            get { return _elternKnotenId; }
            set
            {
                if (_elternKnotenId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => ElternKnotenId, _elternKnotenId);

                _elternKnotenId = value;
                RaisePropertyChanged(() => ElternKnotenId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "BauteilVerwendung", typeof(Resources))]
        public BauteilVerwendung BauteilVerwendung
        {
            get { return _bauteilVerwendung; }
            set
            {
                if (_bauteilVerwendung == value)
                    return;

                var previousValue = _bauteilVerwendung;
                _bauteilVerwendung = value;
                FixupManyToOneProperty<Baumknoten, BauteilVerwendung>(previousValue, x => x.BauteilVerwendung, null);

                RaiseNavigationPropertyChanged(() => BauteilVerwendung);
            }
        }

        [Browsable(false)]
        public long? BauteilVerwendungId
        {
            get { return _bauteilVerwendungId; }
            set
            {
                if (_bauteilVerwendungId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => BauteilVerwendungId, _bauteilVerwendungId);

                _bauteilVerwendungId = value;
                RaisePropertyChanged(() => BauteilVerwendungId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "BaugruppeVerwendung", typeof(Resources))]
        public BaugruppeVerwendung BaugruppeVerwendung
        {
            get { return _baugruppeVerwendung; }
            set
            {
                if (_baugruppeVerwendung == value)
                    return;

                var previousValue = _baugruppeVerwendung;
                _baugruppeVerwendung = value;
                FixupManyToOneProperty<Baumknoten, BaugruppeVerwendung>(previousValue, x => x.BaugruppeVerwendung, null);

                RaiseNavigationPropertyChanged(() => BaugruppeVerwendung);
            }
        }

        [Browsable(false)]
        public long? BaugruppeVerwendungId
        {
            get { return _baugruppeVerwendungId; }
            set
            {
                if (_baugruppeVerwendungId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => BaugruppeVerwendungId, _baugruppeVerwendungId);

                _baugruppeVerwendungId = value;
                RaisePropertyChanged(() => BaugruppeVerwendungId);
            }
        }

        [LocalizedDisplayName(typeof(Baumknoten), "KindKnoten", typeof(Resources))]
        public TrackableCollection<Baumknoten> KindKnoten
        {
            get
            {
                return _kindKnoten;
            }
            private set
            {
                if (KindKnoten == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (KindKnoten != null)
                {
                    KindKnoten.CollectionChanged -= FixupKindKnoten;
                }

                _kindKnoten = value;

                if (KindKnoten != null)
                {
                    KindKnoten.CollectionChanged += FixupKindKnoten;
                }

                RaiseNavigationPropertyChanged(() => KindKnoten);
            }
        }

        private void FixupKindKnoten(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Baumknoten, Baumknoten>(e, x => x.KindKnoten, x => x.ElternKnoten);
        }

        public override string ToString()
        {
            return (Prozessmodul != null ? Prozessmodul.ToString() : string.Empty) +
                (Produktversion != null ? Produktversion.ToString() : string.Empty) +
                (Produkt != null ? Produkt.ToString() : string.Empty) +
                (Auspraegung != null ? Auspraegung.ToString() : string.Empty) +
                (Produktmerkmal != null ? Produktmerkmal.ToString() : string.Empty) +
                (BauteilVerwendung != null ? BauteilVerwendung.ToString() : string.Empty) +
                (BaugruppeVerwendung != null ? BaugruppeVerwendung.ToString() : string.Empty);
        }
    }
}
