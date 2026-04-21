using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(BauteilVerwendung), typeof(Resources))]
    public class BauteilVerwendung : Entity
    {
        private int _menge;
        private Bauteil _bauteil;
        private Prozessmodul _prozessmodul;
        private string _regel;
        private long _bauteilId;
        private long _prozessmodulId;

        [Range(FieldRange.MinDuration, FieldRange.MaxDuration, ErrorMessageResourceName = "BauteilVerwendungMengeRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(BauteilVerwendung), "Menge", typeof(Resources))]
        public int Menge
        {
            get { return _menge; }
            set
            {
                if (_menge == value)
                    return;

                _menge = value;
                RaisePropertyChanged(() => Menge);
            }
        }

        [Required(ErrorMessageResourceName = "BauteilVerwendungRegelRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Expression, ErrorMessageResourceName = "BauteilVerwendungRegelLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(BauteilVerwendung), "Regel", typeof(Resources))]
        public string Regel
        {
            get { return _regel; }
            set
            {
                if (_regel == value)
                    return;

                _regel = value;
                RaisePropertyChanged(() => Regel);
            }
        }

        [LocalizedDisplayName(typeof(BauteilVerwendung), "Bauteil", typeof(Resources))]
        public Bauteil Bauteil
        {
            get { return _bauteil; }
            set
            {
                if (_bauteil == value)
                    return;

                var previousValue = _bauteil;
                _bauteil = value;
                FixupManyToOneProperty<BauteilVerwendung, Bauteil>(previousValue, x => x.Bauteil, null);

                RaiseNavigationPropertyChanged(() => Bauteil);
            }
        }

        [Browsable(false)]
        public long BauteilId
        {
            get { return _bauteilId; }
            set
            {
                if (_bauteilId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => BauteilId, _bauteilId);

                _bauteilId = value;
                RaisePropertyChanged(() => BauteilId);
            }
        }

        [LocalizedDisplayName(typeof(BauteilVerwendung), "Prozessmodul", typeof(Resources))]
        public Prozessmodul Prozessmodul
        {
            get { return _prozessmodul; }
            set
            {
                if (_prozessmodul == value)
                    return;

                var previousValue = _prozessmodul;
                _prozessmodul = value;
                FixupManyToOneProperty<BauteilVerwendung, Prozessmodul>(previousValue, x => x.Prozessmodul, null);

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
