using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Bauteil), typeof(Resources))]
    public class Bauteil : EntityWithBezeichnung
    {
        private decimal _einzelpreis;
        private string _syncId;

        [Range(FieldRange.MinPrice, FieldRange.MaxPrice, ErrorMessageResourceName = "BauteilEinzelpreisRange", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Bauteil), "Einzelpreis", typeof(Resources))]
        public decimal Einzelpreis
        {
            get { return _einzelpreis; }
            set
            {
                if (_einzelpreis == value)
                    return;

                _einzelpreis = value;
                RaisePropertyChanged(() => Einzelpreis);
            }
        }

        [Required(ErrorMessageResourceName = "BauteilSyncIdRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Bezeichnung, ErrorMessageResourceName = "BauteilSyncIdLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Bauteil), "SyncId", typeof(Resources))]
        [Index(IsUnique = true)]
        public string SyncId
        {
            get { return _syncId; }
            set
            {
                if (_syncId == value)
                    return;

                _syncId = value;
                RaisePropertyChanged(() => SyncId);
            }
        }
    }
}
