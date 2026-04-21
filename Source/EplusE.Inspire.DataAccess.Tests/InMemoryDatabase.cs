using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EplusE.Inspire.Common;
using EplusE.Inspire.DomainModel;

namespace EplusE.Inspire.DataAccess.Tests
{
    public abstract class InMemoryDatabase
    {
        private IDictionary<Type, IList> _database;

        protected InMemoryDatabase()
        {
            ResetDatabase();
        }

        public IList<T> GetList<T>() where T : Entity
        {
            return (IList<T>)GetList(typeof(T));
        }

        public IList GetList(Type type)
        {
            return (IList)ObjectCloner.DeepClone(GetInternalList(type));
        }

        public IList<T> GetInternalList<T>() where T : Entity
        {
            return (IList<T>)GetInternalList(typeof(T));
        }

        public IList GetInternalList(Type type)
        {
            if (!_database.ContainsKey(type))
            {
                var genericListType = typeof(List<>).MakeGenericType(type);
                _database.Add(type, (IList)Activator.CreateInstance(genericListType));
            }

            return _database[type];
        }

        protected void ResetDatabase()
        {
            _database = new Dictionary<Type, IList>();
        }

        public long NextId<T>() where T : Entity
        {
            return NextId(typeof(T));
        }

        public long NextId(Type type)
        {
            var list = GetInternalList(type).Cast<Entity>();

            if (!list.Any())
                return 1;

            return list.Max(e => e.Id) + 1;
        }

        public ICollection<Type> Types
        {
            get { return _database.Keys; }
        }

        protected void Remove<T>(T entity) where T : Entity
        {
            var list = GetInternalList<T>();
            var reference = list.Single(e => e.Id == entity.Id);
            list.Remove(reference);
        }
    }
}
