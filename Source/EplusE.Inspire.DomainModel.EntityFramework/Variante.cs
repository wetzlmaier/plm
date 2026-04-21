using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Variante), typeof(Resources))]
    public class Variante : Entity
    {
        private DateTime _datum;
        private Produktversion _produktversion;
        private long _produktversionId;
        private Benutzer _genehmigtVon;
        private long _genehmigtVonId;
        private TrackableCollection<Bestellcode> _bestellcodes;
        private TrackableCollection<Auspraegung> _auspraegungen;

        public Variante()
        {
            Bestellcodes = new TrackableCollection<Bestellcode>();
            Auspraegungen = new TrackableCollection<Auspraegung>();
        }

        [LocalizedDisplayName(typeof(Variante), "Datum", typeof(Resources))]
        [Index(IndexName = "IX_Variante_Datum_Produktversion", IsUnique = true, OrdinalPoistion = 1)]
        public DateTime Datum
        {
            get { return _datum; }
            set
            {
                if (_datum == value)
                    return;

                _datum = value;
                RaisePropertyChanged(() => Datum);
            }
        }

        [LocalizedDisplayName(typeof(Variante), "Produktversion", typeof(Resources))]
        public Produktversion Produktversion
        {
            get { return _produktversion; }
            set
            {
                if (_produktversion == value)
                    return;

                var previousValue = _produktversion;
                _produktversion = value;
                FixupManyToOneProperty<Variante, Produktversion>(previousValue, x => x.Produktversion, null);

                RaiseNavigationPropertyChanged(() => Produktversion);
            }
        }

        [Browsable(false)]
        [Index(IndexName = "IX_Variante_Datum_Produktversion", IsUnique = true)]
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


        [LocalizedDisplayName(typeof(Variante), "Bestellcodes", typeof(Resources))]
        public TrackableCollection<Bestellcode> Bestellcodes
        {
            get
            {
                return _bestellcodes;
            }
            private set
            {
                if (Bestellcodes == value)
                    return;

                ThrowExceptionIfChangeTrackingEnabled();

                if (Bestellcodes != null)
                {
                    Bestellcodes.CollectionChanged -= FixupBestellcodes;
                }

                _bestellcodes = value;

                if (Bestellcodes != null)
                {
                    Bestellcodes.CollectionChanged += FixupBestellcodes;
                }

                RaiseNavigationPropertyChanged(() => Bestellcodes);
            }
        }

        private void FixupBestellcodes(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupOneToManyProperty<Variante, Bestellcode>(e, x => x.Bestellcodes, x => x.Variante);
        }

        [LocalizedDisplayName(typeof(Variante), "GenehmigtVon", typeof(Resources))]
        public Benutzer GenehmigtVon
        {
            get { return _genehmigtVon; }
            set
            {
                if (_genehmigtVon == value)
                    return;

                var previousValue = _genehmigtVon;
                _genehmigtVon = value;
                FixupManyToOneProperty<Variante, Benutzer>(previousValue, x => x.GenehmigtVon, null);

                RaiseNavigationPropertyChanged(() => GenehmigtVon);
            }
        }

        [Browsable(false)]
        public long GenehmigtVonId
        {
            get { return _genehmigtVonId; }
            set
            {
                if (_genehmigtVonId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => GenehmigtVonId, _genehmigtVonId);

                _genehmigtVonId = value;
                RaisePropertyChanged(() => GenehmigtVonId);
            }
        }


        [LocalizedDisplayName(typeof(Variante), "Auspraegungen", typeof(Resources))]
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
                    Auspraegungen.CollectionChanged -= FixupAuspraegungencodes;
                }

                _auspraegungen = value;

                if (Auspraegungen != null)
                {
                    Auspraegungen.CollectionChanged += FixupAuspraegungencodes;
                }

                RaiseNavigationPropertyChanged(() => Auspraegungen);
            }
        }

        private void FixupAuspraegungencodes(object sender, NotifyCollectionChangedEventArgs e)
        {
            FixupManyToManyProperty<Variante, Auspraegung>(e, x => x.Auspraegungen, null);
        }

        public override string ToString()
        {
            var sb=new StringBuilder();

            foreach (var auspraegung in Auspraegungen)
                sb.Append(auspraegung.Bezeichnung);

            return sb.ToString();
        }
    }
}
