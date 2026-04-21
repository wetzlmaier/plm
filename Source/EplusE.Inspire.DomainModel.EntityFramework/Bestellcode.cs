using System.ComponentModel;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Bestellcode), typeof(Resources))]
    public class Bestellcode : EntityWithBezeichnung
    {
        private Variante _variante;
        private long _varianteId;

        [LocalizedDisplayName(typeof(Bestellcode), "Variante", typeof(Resources))]
        public Variante Variante
        {
            get { return _variante; }
            set
            {
                if (_variante == value)
                    return;

                var previousValue = _variante;
                _variante = value;
                FixupManyToOneProperty(previousValue, x => x.Variante, x => x.Bestellcodes);

                RaiseNavigationPropertyChanged(() => Variante);
            }
        }

        [Browsable(false)]
        public long VarianteId
        {
            get { return _varianteId; }
            set
            {
                if (_varianteId == value)
                    return;

                ChangeTracker.RecordOriginalValue(() => VarianteId, _varianteId);

                _varianteId = value;
                RaisePropertyChanged(() => VarianteId);
            }
        }
    }
}
