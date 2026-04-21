using System.ComponentModel.DataAnnotations;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel.EntityFramework.Properties;

namespace EplusE.Inspire.DomainModel.EntityFramework
{
    [LocalizedDisplayName(typeof(Benutzer), typeof(Resources))]
    public class Benutzer : Entity
    {
        private string _name;
        private string _passwort;
        private bool _gesperrt;

        [Required(ErrorMessageResourceName = "BenutzerNameRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Bezeichnung, ErrorMessageResourceName = "BenutzerNameLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Benutzer), "Name", typeof(Resources))]
        [Index(IsUnique = true)]
        public string Name
        {
            get { return _name; }
            set
            {
                if (_name == value)
                    return;

                _name = value;
                RaisePropertyChanged(() => Name);
            }
        }

        [Required(ErrorMessageResourceName = "BenutzerPasswortRequired", ErrorMessageResourceType = typeof(Resources))]
        [StringLength(FieldLength.Bezeichnung, ErrorMessageResourceName = "BenutzerPasswortLength", ErrorMessageResourceType = typeof(Resources))]
        [LocalizedDisplayName(typeof(Benutzer), "Passwort", typeof(Resources))]
        public string Passwort
        {
            get { return _passwort; }
            set
            {
                if (_passwort == value)
                    return;

                _passwort = value;
                RaisePropertyChanged(() => Passwort);
            }
        }

        [LocalizedDisplayName(typeof(Benutzer), "Gesperrt", typeof(Resources))]
        public bool Gesperrt
        {
            get { return _gesperrt; }
            set
            {
                if (_gesperrt == value)
                    return;

                _gesperrt = value;
                RaisePropertyChanged(() => Gesperrt);
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
