using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(ProduktmerkmalZuordnung), typeof(Resources))]
    public class ProduktmerkmalZuordnung : Entity
    {
        private bool _optional;
        private int _reihenfolge;
        private long _produktmerkmalId;
        private long _produktversionId;
        private Produktmerkmal _produktmerkmal;
        private Produktversion _produktversion;

        [LocalizedDisplayName(typeof(ProduktmerkmalZuordnung), "Optional", typeof(Resources))]
        public bool Optional
        {
            get { return _optional; }
            set
            {
                if (_optional == value)
                    return;

                _optional = value;
                RaisePropertyChanged(() => Optional);
            }
        }

        [Range(FieldRange.MinOrder, FieldRange.MaxOrder, ErrorMessageResourceName = "ProduktmerkmalZuordnungReihenfolgeRange", ErrorMessageResourceType = typeof(Resources))]
        [Index(IndexName = "IX_ProduktmerkmalZuordnung_Reihenfolge", IsUnique = true)]
        [LocalizedDisplayName(typeof(ProduktmerkmalZuordnung), "Reihenfolge", typeof(Resources))]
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

        public Produktmerkmal Produktmerkmal
        {
            get { return _produktmerkmal; }
            set
            {
                if (_produktmerkmal == value)
                    return;

                var previousValue = _produktmerkmal;
                _produktmerkmal = value;
                FixupManyToOneProperty<ProduktmerkmalZuordnung, Produktmerkmal>(previousValue, x => x.Produktmerkmal, null);

                RaiseNavigationPropertyChanged(() => Produktmerkmal);
            }
        }

        [Browsable(false)]
        [Index(IndexName = "IX_ProduktmerkmalZuordnung", IsUnique = true)]
        public long ProduktmerkmalId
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

        [LocalizedDisplayName(typeof(ProduktmerkmalZuordnung), "Produktversion", typeof(Resources))]
        public Produktversion Produktversion
        {
            get { return _produktversion; }
            set
            {
                if (_produktversion == value)
                    return;

                var previousValue = _produktversion;
                _produktversion = value;
                FixupManyToOneProperty(previousValue, x => x.Produktversion, y => y.ProduktmerkmalZuordnungen);

                RaiseNavigationPropertyChanged(() => Produktversion);
            }
        }

        [Browsable(false)]
        [Index(IndexName = "IX_ProduktmerkmalZuordnung", IsUnique = true, OrdinalPoistion = 1)]
        [Index(IndexName = "IX_ProduktmerkmalZuordnung_Reihenfolge", IsUnique = true, OrdinalPoistion = 1)]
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
    }
}
