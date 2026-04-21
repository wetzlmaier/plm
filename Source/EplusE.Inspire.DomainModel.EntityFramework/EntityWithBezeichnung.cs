using System;
using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    public abstract class EntityWithBezeichnung : Entity, IComparable
    {
        private string _bezeichnung;

        [Required(ErrorMessageResourceName = "EntityWithBezeichnungBezeichnungRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Bezeichnung, ErrorMessageResourceName = "EntityWithBezeichnungBezeichnungLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(EntityWithBezeichnung), "Bezeichnung", typeof(Resources))]
        [Index(IsUnique = true)]
        public string Bezeichnung
        {
            get { return _bezeichnung; }
            set
            {
                if (_bezeichnung == value)
                    return;

                _bezeichnung = value;
                RaisePropertyChanged(() => Bezeichnung);
            }
        }

        public override string ToString()
        {
            return Bezeichnung;
        }

        public virtual int CompareTo(object obj)
        {
            if (obj!=null && obj.GetType()==GetType())
            {
                return string.Compare(Bezeichnung, ((EntityWithBezeichnung)obj).Bezeichnung, StringComparison.CurrentCulture);
            }
            return -1;
        }
    }
}
