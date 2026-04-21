using System;
using System.Collections.Generic;

namespace EplusE.Inspire.DomainModel.Tests
{
    public class Person : Entity
    {
        public string Name { get; set; }
    }

    public class PersonNameComparer:IComparer<Person>
    {
        public int Compare(Person x, Person y)
        {
            return String.CompareOrdinal(x.Name, y.Name);
        }
    }
}
