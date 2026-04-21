using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Serialization;
using EplusE.Inspire.Common.ComponentModel;
using EplusE.Inspire.Common.Linq.Expressions;

namespace EplusE.Inspire.DomainModel
{
    /// <summary>
    /// Base class for entities.
    /// </summary>
    public abstract class Entity : DataErrorInfo, IEntity
    {
        private ObjectChangeTracker _changeTracker;
        private long _id;
        private static readonly Dictionary<Type, List<PropertyInfo>> NavigationReferencePropertyChache;
        private static readonly Dictionary<Type, List<PropertyInfo>> NavigationCollectionPropertyChache;
        private static readonly MethodInfo ClearMethod;

        static Entity()
        {
            ClearMethod = typeof (IList).GetMethod("Clear");
            NavigationReferencePropertyChache = new Dictionary<Type, List<PropertyInfo>>();
            NavigationCollectionPropertyChache = new Dictionary<Type, List<PropertyInfo>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Entity"/> class.
        /// </summary>
        protected Entity()
        {
            List<PropertyInfo> navigationReferencePropertyChache;
            if (!NavigationReferencePropertyChache.TryGetValue(GetType(), out navigationReferencePropertyChache))
            {
                navigationReferencePropertyChache = new List<PropertyInfo>();
                NavigationReferencePropertyChache.Add(GetType(), navigationReferencePropertyChache);
            }

            List<PropertyInfo> navigationCollectionPropertyChache;
            if (!NavigationCollectionPropertyChache.TryGetValue(GetType(), out navigationCollectionPropertyChache))
            {
                navigationCollectionPropertyChache = new List<PropertyInfo>();
                NavigationCollectionPropertyChache.Add(GetType(), navigationCollectionPropertyChache);
            }

            foreach (PropertyInfo propertyInfo in GetType().GetProperties())
            {
                if (typeof(Entity).IsAssignableFrom(propertyInfo.PropertyType))
                    navigationReferencePropertyChache.Add(propertyInfo);

                if (typeof(TrackableCollection<>).IsAssignableFrom(propertyInfo.PropertyType))
                    navigationCollectionPropertyChache.Add(propertyInfo);
            }
        }

        /// <summary>
        /// Throws an <see cref="InvalidOperationException"/> if <see cref="ObjectChangeTracker.ChangeTrackingEnabled"/> is enabled.
        /// </summary>
        protected void ThrowExceptionIfChangeTrackingEnabled()
        {
            if (ChangeTracker.ChangeTrackingEnabled)
            {
                throw new InvalidOperationException("Cannot set the FixupChangeTrackingCollection when ChangeTracking is enabled");
            }
        }

        /// <summary>
        /// <see cref="IEntity.Id"/>
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id
        {
            get
            {
                return _id;
            }
            set
            {
                if (_id != value)
                {
                    if (ChangeTracker.ChangeTrackingEnabled && ChangeTracker.State != ObjectState.Added && !IsDeserializing)
                    {
                        throw new InvalidOperationException("The property 'Id' is part of the object's key and cannot be changed. Changes to key properties can only be made when the object is not being tracked or is in the Added state.");
                    }

                    _id = value;
                    RaisePropertyChanged(() => Id);
                }
            }
        }

        /// <summary>
        /// Returns true, if the deserialization is in progress.
        /// </summary>
        protected bool IsDeserializing { get; private set; }

        /// <summary>
        /// <see cref="IEntity.OnDeserializingMethod"/>
        /// </summary>
        /// <param name="context"></param>
        [OnDeserializing]
        public void OnDeserializingMethod(StreamingContext context)
        {
            IsDeserializing = true;
        }

        /// <summary>
        /// <see cref="IEntity.OnDeserializedMethod"/>
        /// </summary>
        /// <param name="context"></param>
        [OnDeserialized]
        public void OnDeserializedMethod(StreamingContext context)
        {
            IsDeserializing = false;
        }

        /// <summary>
        /// Returns true, if the serialization is in progress.
        /// </summary>
        protected bool IsSerializing { get; private set; }

        [OnSerializing]
        public void OnSerializingMethod(StreamingContext context)
        {
            IsSerializing = true;
        }

        /// <summary>
        /// <see cref="IEntity.OnSerializedMethod"/>
        /// </summary>
        /// <param name="context"></param>
        [OnSerialized]
        public void OnSerializedMethod(StreamingContext context)
        {
            IsSerializing = false;
        }

        /// <summary>
        /// <see cref="IEntity.RowVersion"/>
        /// </summary>
        [ConcurrencyCheck]
        public long RowVersion { get; set; }

        /// <summary>
        /// <see cref="IEntity.IncrementVersion"/>
        /// </summary>
        public void IncrementVersion()
        {
            RowVersion++;
        }

        /// <summary>
        /// <see cref="IEntity.IsTransient"/>
        /// </summary>
        [NotMapped]
        public bool IsTransient
        {
            get { return Id == 0; }
        }

        #region ChangeTracking
        /// <summary>
        /// Raises the <see cref="INotifyPropertyChanged.PropertyChanged"/> event.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="property"></param>
        protected new void RaisePropertyChanged<T>(Expression<Func<T>> property)
        {
            if (ChangeTracker.State != ObjectState.Added && ChangeTracker.State != ObjectState.Deleted)
            {
                ChangeTracker.State = ObjectState.Modified;
            }

            base.RaisePropertyChanged(property);
        }

        /// <summary>
        /// Raises the <see cref="INotifyPropertyChanged.PropertyChanged"/> event on navigation properties.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="property"></param>
        protected virtual void RaiseNavigationPropertyChanged<T>(Expression<Func<T>> property)
        {
            base.RaisePropertyChanged(property);
        }

        /// <summary>
        /// <see cref="IObjectWithChangeTracker.ChangeTracker"/>
        /// </summary>
        [NotMapped]
        [DataMember]
        public ObjectChangeTracker ChangeTracker
        {
            get
            {
                if (_changeTracker == null)
                {
                    _changeTracker = new ObjectChangeTracker();
                    _changeTracker.ObjectStateChanging += HandleObjectStateChanging;
                }
                return _changeTracker;
            }
            set
            {
                if (_changeTracker != null)
                {
                    _changeTracker.ObjectStateChanging -= HandleObjectStateChanging;
                }
                _changeTracker = value;
                if (_changeTracker != null)
                {
                    _changeTracker.ObjectStateChanging += HandleObjectStateChanging;
                }
            }
        }

        private void HandleObjectStateChanging(object sender, ObjectStateChangingEventArgs e)
        {
            if (e.NewState == ObjectState.Deleted)
            {
                ClearNavigationProperties();
            }
        }

        /// <summary>
        /// <see cref="IEntity.ClearNavigationProperties"/>
        /// </summary>
        public void ClearNavigationProperties()
        {
            foreach (PropertyInfo propertyInfo in NavigationReferencePropertyChache[GetType()])
                propertyInfo.SetValue(this, null, null);

            foreach (PropertyInfo propertyInfo in NavigationCollectionPropertyChache[GetType()])
            {
                object collection=propertyInfo.GetValue(this, null);
                ClearMethod.Invoke(collection, null);
            }
        }

        /// <summary>
        /// Fixes the references in a many to many relationship.
        /// </summary>
        /// <typeparam name="TEntity">The entity type.</typeparam>
        /// <typeparam name="TNavigationEntity">The type of the navigation property.</typeparam>
        /// <param name="e"></param>
        /// <param name="targetPath"></param>
        /// <param name="sourcePath"></param>
        protected void FixupManyToManyProperty<TEntity, TNavigationEntity>(NotifyCollectionChangedEventArgs e, Expression<Func<TEntity, TrackableCollection<TNavigationEntity>>> targetPath, Expression<Func<TNavigationEntity, TrackableCollection<TEntity>>> sourcePath) 
            where TNavigationEntity : Entity
            where TEntity:Entity
        {
            if (targetPath == null)
                throw new ArgumentNullException("targetPath");

            PropertyInfo sourceProperty = null;
            if (sourcePath != null)
                sourceProperty = typeof(TNavigationEntity).GetProperty(ExpressionHelper.GetPropertyPath(sourcePath));

            var targetName = ExpressionHelper.GetPropertyPath(targetPath);
            var entity = this as TEntity;

            if (e.NewItems != null)
            {
                foreach (TNavigationEntity item in e.NewItems)
                {
                    if (sourceProperty != null)
                    {
                        var sourceValue = (TrackableCollection<TEntity>)sourceProperty.GetValue(item, null);

                        if (entity != null && !sourceValue.Contains(entity))
                        {
                            sourceValue.Add(entity);
                        }
                    }

                    if (ChangeTracker.ChangeTrackingEnabled)
                    {
                        if (!item.ChangeTracker.ChangeTrackingEnabled)
                        {
                            item.StartTracking();
                        }
                        ChangeTracker.RecordAdditionToCollectionProperties(targetName, item);
                    }
                }
            }

            if (e.OldItems != null)
            {
                foreach (TNavigationEntity item in e.OldItems)
                {
                    if (sourceProperty != null)
                    {
                        var sourceValue = (TrackableCollection<TEntity>) sourceProperty.GetValue(item, null);

                        if (entity!=null && sourceValue.Contains(entity))
                        {
                            sourceValue.Remove(entity);
                        }
                    }

                    if (ChangeTracker.ChangeTrackingEnabled)
                    {
                        ChangeTracker.RecordRemovalFromCollectionProperties(targetName, item);
                    }
                }
            }
        }

        /// <summary>
        /// Fixes the references in an one to many relationship.
        /// </summary>
        /// <typeparam name="TEntity">The entity type.</typeparam>
        /// <typeparam name="TNavigationEntity">The type of the navigation property.</typeparam>
        /// <param name="e"></param>
        /// <param name="targetPath"></param>
        /// <param name="sourcePath"></param>
        protected void FixupOneToManyProperty<TEntity, TNavigationEntity>(NotifyCollectionChangedEventArgs e, Expression<Func<TEntity, TrackableCollection<TNavigationEntity>>> targetPath, Expression<Func<TNavigationEntity, TEntity>> sourcePath) 
            where TNavigationEntity : Entity
            where TEntity:Entity
        {
            if (targetPath==null)
                throw new ArgumentNullException("targetPath");

            PropertyInfo sourceProperty=null;
            if (sourcePath!=null)
                sourceProperty = typeof(TNavigationEntity).GetProperty(ExpressionHelper.GetPropertyPath(sourcePath));

            var targetName = ExpressionHelper.GetPropertyPath(targetPath);

            if (e.NewItems != null)
            {
                foreach (TNavigationEntity item in e.NewItems)
                {
                    if (sourceProperty!=null)
                        sourceProperty.SetValue(item, this, null);

                    if (ChangeTracker.ChangeTrackingEnabled)
                    {
                        if (!item.ChangeTracker.ChangeTrackingEnabled)
                        {
                            item.StartTracking();
                        }
                        ChangeTracker.RecordAdditionToCollectionProperties(targetName, item);
                    }
                }
            }

            if (e.OldItems != null)
            {
                foreach (TNavigationEntity item in e.OldItems)
                {
                    if (sourceProperty != null)
                    {
                        var sourceValue = sourceProperty.GetValue(item, null);

                        if (ReferenceEquals(sourceValue, this))
                        {
                            sourceProperty.SetValue(item, null, null);
                        }
                    }

                    if (ChangeTracker.ChangeTrackingEnabled)
                    {
                        ChangeTracker.RecordRemovalFromCollectionProperties(targetName, item);
                    }
                }
            }
        }

        /// <summary>
        /// Fixes the references in a many to one relationship.
        /// </summary>
        /// <typeparam name="TEntity">The entity type.</typeparam>
        /// <typeparam name="TNavigationEntity">The type of the navigation property.</typeparam>
        /// <param name="previousValue"></param>
        /// <param name="targetPath"></param>
        /// <param name="sourcePath"></param>
        protected void FixupManyToOneProperty<TEntity, TNavigationEntity>(TNavigationEntity previousValue, Expression<Func<TEntity, TNavigationEntity>> targetPath, Expression<Func<TNavigationEntity, TrackableCollection<TEntity>>> sourcePath)
            where TNavigationEntity : Entity
            where TEntity : Entity
        {
            if (targetPath==null)
                throw new ArgumentNullException("targetPath");

            PropertyInfo sourceProperty=null;
            if (sourcePath!=null)
                sourceProperty = typeof(TNavigationEntity).GetProperty(ExpressionHelper.GetPropertyPath(sourcePath));

            var entity = this as TEntity;

            if (previousValue != null && sourceProperty != null)
            {
                var previousSourceValue = (TrackableCollection<TEntity>)sourceProperty.GetValue(previousValue, null);
                if (entity != null && previousSourceValue.Contains(entity))
                {
                    Debug.Assert(previousSourceValue.Remove(entity));
                }
            }

            string targetName = ExpressionHelper.GetPropertyPath(targetPath);
            var targetProperty = typeof(TEntity).GetProperty(targetName);
            var targetValue = (TNavigationEntity)targetProperty.GetValue(this, null);
            var idProperty = typeof(TEntity).GetProperty(targetName + ExpressionHelper.GetPropertyPath<Entity>(x => x.Id));

            if (targetValue != null)
            {
                if (sourceProperty != null)
                {
                    var sourceValue = (TrackableCollection<TEntity>) sourceProperty.GetValue(targetValue, null);

                    if (entity != null && !sourceValue.Contains(entity))
                    {
                        sourceValue.Add(entity);
                    }
                }

                idProperty.SetValue(entity, targetValue.Id, null);
            }
            else 
            {
                if (idProperty.PropertyType == typeof(long?))
                    idProperty.SetValue(entity, null, null);
                else
                    idProperty.SetValue(entity, 0, null);
            } 

            if (ChangeTracker.ChangeTrackingEnabled)
            {
                if (ChangeTracker.OriginalValues.ContainsKey(targetName)
                    && (ChangeTracker.OriginalValues[targetName] == targetValue))
                {
                    ChangeTracker.OriginalValues.Remove(targetName);
                }
                else
                {
                    ChangeTracker.RecordOriginalValue(targetName, previousValue);
                }
                if (targetValue != null && !targetValue.ChangeTracker.ChangeTrackingEnabled)
                {
                    targetValue.StartTracking();
                }
            }
        }

        #endregion

        /// <summary>
        /// <see cref="IComparable{T}.CompareTo"/>
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int CompareTo(IEntity other)
        {
            return Id.CompareTo(other.Id);
        }
    }
}
