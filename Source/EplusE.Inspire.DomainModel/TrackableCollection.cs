using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using EplusE.Inspire.Common;

namespace EplusE.Inspire.DomainModel
{
    /// <summary>
    /// An <see cref="ObservableCollection{T}"/> that raises individual item removal notifications on clear and prevents adding duplicates.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [CollectionDataContract]
    public class TrackableCollection<T> : ObservableCollection<T> where T : Entity
    {
        private static readonly EntityComparer<T> Comparer = new EntityComparer<T>();

        static TrackableCollection()
        {
            Comparer = new EntityComparer<T>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrackableCollection{T}"/> class.
        /// </summary>
        public TrackableCollection()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrackableCollection{T}"/> class.
        /// </summary>
        /// <param name="collection"></param>
        public TrackableCollection(IEnumerable<T> collection)
            : base(collection)
        {
        }

        /// <summary>
        /// <see cref="ObservableCollection{T}.ClearItems"/>
        /// </summary>
        protected override void ClearItems()
        {
            new List<T>(this).ForEach(t => Remove(t));
        }

        /// <summary>
        /// <see cref="ObservableCollection{T}.InsertItem"/>
        /// </summary>
        /// <param name="index"></param>
        /// <param name="item"></param>
        protected override void InsertItem(int index, T item)
        {
            if (!Contains(item))
            {
                base.InsertItem(index, item);
            }
        }

        /// <summary>
        /// <see cref="Collection{T}.Contains"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public new bool Contains(T item)
        {
            return IndexOf(item) >= 0;
        }

        /// <summary>
        /// <see cref="Collection{T}.IndexOf"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public new int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
            {
                if ((Comparer.Equals(this[i], item) && !item.IsTransient) || (Equals(this[i], item) && item.IsTransient))
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Sorts the <see cref="TrackableCollection{T}"/>.
        /// </summary>
        public void Sort()
        {
            Sort((IComparer<T>)null);
        }

        /// <summary>
        /// Sorts the <see cref="TrackableCollection{T}"/>.
        /// </summary>
        /// <param name="comparer"></param>
        public void Sort(IComparer<T> comparer)
        {
            if (typeof(T).GetInterface("IComparable") == null && typeof(T).GetInterface("IComparable`1") == null)
                throw new NotSupportedException("At least one object must implement IComparable");

            if (Count < 2)
                return;

            List<T> sorted = this.OrderBy(x => x, comparer).ToList();

            Clear();
            foreach (var item in sorted)
                Add(item);
        }

        /// <summary>
        /// Sorts the <see cref="TrackableCollection{T}"/>.
        /// </summary>
        /// <param name="comparison"></param>
        public void Sort(Comparison<T> comparison)
        {
            if (comparison == null)
                throw new ArgumentNullException("comparison");

            Sort(new FunctorComparer<T>(comparison));
        }
    }
}
