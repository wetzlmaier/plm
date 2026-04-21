using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Notiz), typeof(Resources))]
    public class Notiz : EntityWithBezeichnung
    {
        private Anweisung _anweisung;
        private long _anweisungId;
        private string _text;

        [Required(ErrorMessageResourceName = "NotizTextRequired", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Notiz), "Text", typeof(Resources))]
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

        [LocalizedDisplayName(typeof(Notiz), "Anweisung", typeof(Resources))]
        public Anweisung Anweisung
        {
            get { return _anweisung; }
            set
            {
                if (_anweisung == value)
                    return;

                var previousValue = _anweisung;
                _anweisung = value;
                FixupManyToOneProperty(previousValue, x => x.Anweisung, x => x.Notizen);

                RaiseNavigationPropertyChanged(() => Anweisung);
            }
        }

        [Browsable(false)]
        public long AnweisungId
        {
            get { return _anweisungId; }
            set
            {
                if (_anweisungId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => AnweisungId, _anweisungId);

                _anweisungId = value;
                RaisePropertyChanged(() => AnweisungId);
            }
        }
    }
}
