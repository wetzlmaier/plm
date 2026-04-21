using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace EplusE.Inspire.DomainModel
{
    [CollectionDataContract(Name = "OriginalValuesDictionary",
        ItemName = "OriginalValues", KeyName = "Name", ValueName = "OriginalValue")]
    public class OriginalValuesDictionary : Dictionary<string, Object> { }

}
