using System;

namespace EplusE.Inspire.DomainModel
{
    public class ObjectStateChangingEventArgs : EventArgs
    {
        public ObjectState NewState { get; set; }
    }
}
