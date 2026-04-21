using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Anweisung), typeof(Resources))]
    public class Anweisung : EntityWithBezeichnung
    {
        private TrackableCollection<Notiz> _notizen;
        private Anweisungstyp _anweisungstyp;
        private long _anweisungstypId;
        private decimal _kosten;
        private string _text;
        private int _dauer;
        private int _reihenfolge;
        private int _produktionsmethode;
        private Produktversion _produktversion;
        private Prozessmodul _prozessmodul;
        private long _produktversionId;
        private long _prozessmodulId;

        public Anweisung()
        {
            Notizen = new TrackableCollection<Notiz>();
        }

        [Range(FieldRange.MinPrice, FieldRange.MaxPrice, ErrorMessageResourceName = "AnweisungKostenRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Anweisung), "Kosten", typeof(Resources))]
        public decimal Kosten
        {
            get { return _kosten; }
            set
            {
                if (_kosten == value)
                    return;

                _kosten = value;
                RaisePropertyChanged(() => Kosten);
            }
        }

        [Required(ErrorMessageResourceName = "AnweisungTextRequired", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Anweisung), "Text", typeof(Resources))]
        public string Text
        {
            get { return _text; }
            set
            {
                if (_text == value)
                    return;

                _text = value;
                RaisePropertyChanged(() => Text);
            }
        }

        [Range(FieldRange.MinDuration, FieldRange.MaxDuration, ErrorMessageResourceName = "AnweisungDauerRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Anweisung), "Dauer", typeof(Resources))]
        public int Dauer
        {
            get { return _dauer; }
            set
            {
                if (_dauer == value)
                    return;

                _dauer = value;
                RaisePropertyChanged(() => Dauer);
            }
        }

        [LocalizedDisplayName(typeof(Anweisung), "Anweisungstyp", typeof(Resources))]
        public Anweisungstyp Anweisungstyp
        {
            get { return _anweisungstyp; }
            set
            {
                if (_anweisungstyp == value)
                    return;

                var previousValue = _anweisungstyp;
                _anweisungstyp = value;
                FixupManyToOneProperty<Anweisung, Anweisungstyp>(previousValue, x => x.Anweisungstyp, null);

                RaiseNavigationPropertyChanged(() => Anweisungstyp);
            }
        }

        [Browsable(false)]
        public long AnweisungstypId
        {
            get { return _anweisungstypId; }
            set
            {
                if (_anweisungstypId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => AnweisungstypId, _anweisungstypId);

                _anweisungstypId = value;
                RaisePropertyChanged(() => AnweisungstypId);
            }
        }

        [LocalizedDisplayName(typeof(Anweisung), "Notizen", typeof(Resources))]
        public TrackableCollection<Notiz> Notizen
        {
            get
            {
                return _notizen;
            }
            private set
            {
                if (Notizen == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Notizen != null)
                {
                    Notizen.CollectionChanged -= FixupNotizen;
                }

                _notizen = value;

                if (Notizen != null)
                {
                    Notizen.CollectionChanged += FixupNotizen;
                }

                RaiseNavigationPropertyChanged(()=>Notizen);
            }            
        }

        private void FixupNotizen(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Anweisung, Notiz>(e, x => x.Notizen, x => x.Anweisung);
        }


        [Range(FieldRange.MinOrder, FieldRange.MaxOrder, ErrorMessageResourceName = "AnweisungReihenfolgeRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Anweisung), "Reihenfolge", typeof(Resources))]
        public int Reihenfolge
        {
            get { return _reihenfolge; }
            set
            {
                if (_reihenfolge == value)
                    return;

                _reihenfolge = value;
                RaisePropertyChanged(() => Reihenfolge);
            }
        }

        [Range(FieldRange.MinPositive, FieldRange.MaxPositive, ErrorMessageResourceName = "AnweisungProduktionsmethodeRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Anweisung), "Produktionsmethode", typeof(Resources))]
        public int Produktionsmethode
        {
            get { return _produktionsmethode; }
            set
            {
                if (_produktionsmethode == value)
                    return;

                _produktionsmethode = value;
                RaisePropertyChanged(() => Produktionsmethode);
            }
        }

        [LocalizedDisplayName(typeof(Anweisung), "Produktversion", typeof(Resources))]
        public Produktversion Produktversion
        {
            get { return _produktversion; }
            set
            {
                if (_produktversion == value)
                    return;

                var previousValue = _produktversion;
                _produktversion = value;
                FixupManyToOneProperty(previousValue, x => x.Produktversion, x => x.Anweisungen);

                RaiseNavigationPropertyChanged(() => Produktversion);
            }
        }

        [Browsable(false)]
        [Index(IndexName = "IX_Anweisung_Bezeichnung", IsUnique = true, OrdinalPoistion = 1)]
        public long ProduktversionId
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

        [LocalizedDisplayName(typeof(Anweisung), "Prozessmodul", typeof(Resources))]
        public Prozessmodul Prozessmodul
        {
            get { return _prozessmodul; }
            set
            {
                if (_prozessmodul == value)
                    return;

                var previousValue = _prozessmodul;
                _prozessmodul = value;
                FixupManyToOneProperty<Anweisung, Prozessmodul>(previousValue, x => x.Prozessmodul, null);

                RaiseNavigationPropertyChanged(() => Prozessmodul);
            }
        }

        [Browsable(false)]
        public long ProzessmodulId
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


    }
}
