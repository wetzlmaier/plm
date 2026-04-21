using System.Collections.Generic;
using System.Runtime.Serialization;

namespace EplusE.Inspire.DomainModel
{
    [CollectionDataContract(ItemName = "ObjectValue")]
    public class ObjectList : List<object> { }
}
