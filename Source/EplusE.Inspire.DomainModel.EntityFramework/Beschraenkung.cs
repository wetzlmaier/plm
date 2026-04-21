using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Beschraenkung), typeof(Resources))]
    public class Beschraenkung : Entity
    {
        private string _wenn;
        private string _dann;
        private Produktversion _produktversion;
        private long _produktversionId;
        private int _verknuepfung;

        [Required(ErrorMessageResourceName = "BeschraenkungWennRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Expression, ErrorMessageResourceName = "BeschraenkungWennLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Beschraenkung), "Wenn", typeof(Resources))]
        public string Wenn
        {
            get { return _wenn; }
            set
            {
                if (_wenn == value)
                    return;

                _wenn = value;
                RaisePropertyChanged(() => Wenn);
            }
        }

        [Required(ErrorMessageResourceName = "BeschraenkungDannRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Expression, ErrorMessageResourceName = "BeschraenkungDannLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Beschraenkung), "Dann", typeof(Resources))]
        public string Dann
        {
            get { return _dann; }
            set
            {
                if (_dann == value)
                    return;

                _dann = value;
                RaisePropertyChanged(() => Dann);
            }
        }

        [LocalizedDisplayName(typeof(Beschraenkung), "Produktversion", typeof(Resources))]
        public Produktversion Produktversion
        {
            get { return _produktversion; }
            set
            {
                if (_produktversion == value)
                    return;

                var previousValue = _produktversion;
                _produktversion = value;
                FixupManyToOneProperty(previousValue, x => x.Produktversion, y => y.Beschraenkungen);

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

        [LocalizedDisplayName(typeof(Beschraenkung), "Verknuepfung", typeof(Resources))]
        public int Verknuepfung
        {
            get
            {
                return _verknuepfung;
            }
            set
            {
                if (_verknuepfung == value)
                    return;

                _verknuepfung = value;
                RaisePropertyChanged(() => Verknuepfung);
            }
        }

        public override string ToString()
        {
            return Wenn + " => " + Dann;
        }
    }
}
