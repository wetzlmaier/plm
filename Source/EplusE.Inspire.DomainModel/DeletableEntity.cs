using System.ComponentModel.DataAnnotations;

namespace EplusE.Inspire.DomainModel
{
    public abstract class DeletableEntity : Entity
    {
        private bool _isDeleted;

        public bool IsDeleted
        {
            get { return _isDeleted; }
            set
            {
                if (_isDeleted == value)
                    return;

                _isDeleted = value;
                RaisePropertyChanged(() => IsDeleted);
            }
        }
    }
}
