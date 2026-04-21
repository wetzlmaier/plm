using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Statusverlauf), typeof(Resources))]
    public class Statusverlauf : Entity
    {
        private string _kommentar;
        private DateTime _datum;
        private Produktversion _produktversion;
        private Benutzer _benutzer;
        private Status _status;
        private long _produktversionId;
        private long _benutzerId;
        private long _statusId;

        [LocalizedDisplayName(typeof(Statusverlauf), "Datum", typeof(Resources))]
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

        [Required(ErrorMessageResourceName = "StatusverlaufKommentarRequired", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Statusverlauf), "Kommentar", typeof(Resources))]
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

        [LocalizedDisplayName(typeof(Statusverlauf), "Produktversion", typeof(Resources))]
        public Produktversion Produktversion
        {
            get { return _produktversion; }
            set
            {
                if (_produktversion == value)
                    return;

                var previousValue = _produktversion;
                _produktversion = value;
                FixupManyToOneProperty(previousValue, x => x.Produktversion, y => y.Statusverlauf);

                RaiseNavigationPropertyChanged(() => Produktversion);
            }
        }

        [Browsable(false)]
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

        [LocalizedDisplayName(typeof(Statusverlauf), "Benutzer", typeof(Resources))]
        public Benutzer Benutzer
        {
            get { return _benutzer; }
            set
            {
                if (_benutzer == value)
                    return;

                var previousValue = _benutzer;
                _benutzer = value;
                FixupManyToOneProperty<Statusverlauf, Benutzer>(previousValue, x => x.Benutzer, null);

                RaiseNavigationPropertyChanged(() => Benutzer);
            }
        }

        [Browsable(false)]
        public long BenutzerId
        {
            get { return _benutzerId; }
            set
            {
                if (_benutzerId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => BenutzerId, _benutzerId);

                _benutzerId = value;
                RaisePropertyChanged(() => BenutzerId);
            }
        }

        [LocalizedDisplayName(typeof(Statusverlauf), "Status", typeof(Resources))]
        public Status Status
        {
            get { return _status; }
            set
            {
                if (_status == value)
                    return;

                var previousValue = _status;
                _status = value;
                FixupManyToOneProperty<Statusverlauf, Status>(previousValue, x => x.Status, null);

                RaiseNavigationPropertyChanged(() => Status);
            }
        }

        [Browsable(false)]
        public long StatusId
        {
            get { return _statusId; }
            set
            {
                if (_statusId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => StatusId, _statusId);

                _statusId = value;
                RaisePropertyChanged(() => StatusId);
            }
        }

        public override string ToString()
        {
            return Datum + ": Version: " + Produktversion + ", Benutzer: " + Benutzer + ", Status: " + Status;
        }
    }
}
