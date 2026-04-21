using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(BaugruppeVerwendung), typeof(Resources))]
    public class BaugruppeVerwendung : Entity
    {
        private string _regel;
        private Baugruppe _baugruppe;
        private Prozessmodul _prozessmodul;
        private long _baugruppeId;
        private long _prozessmodulId;

        [LocalizedDisplayName(typeof(BaugruppeVerwendung), "Baugruppe", typeof(Resources))]
        public Baugruppe Baugruppe
        {
            get { return _baugruppe; }
            set
            {
                if (_baugruppe == value)
                    return;

                var previousValue = _baugruppe;
                _baugruppe = value;
                FixupManyToOneProperty<BaugruppeVerwendung, Baugruppe>(previousValue, x => x.Baugruppe, null);

                RaiseNavigationPropertyChanged(() => Baugruppe);
            }
        }

        [Browsable(false)]
        public long BaugruppeId
        {
            get { return _baugruppeId; }
            set
            {
                if (_baugruppeId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => BaugruppeId, _baugruppeId);

                _baugruppeId = value;
                RaisePropertyChanged(() => BaugruppeId);
            }
        }

        [Required(ErrorMessageResourceName = "BaugruppeVerwendungRegelRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Expression, ErrorMessageResourceName = "BaugruppeVerwendungRegelLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(BaugruppeVerwendung), "Regel", typeof(Resources))]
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

        [LocalizedDisplayName(typeof(BaugruppeVerwendung), "Prozessmodul", typeof(Resources))]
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
