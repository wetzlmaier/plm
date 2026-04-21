using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using EplusE.Inspire.Common.ComponentModel;

namespace EplusE.Inspire.DomainModel
{
    /// <summary>
    /// Interface for entities.
    /// </summary>
    public interface IEntity : IExtendedDataErrorInfo, IObjectWithChangeTracker, INotifyPropertyChanged, IComparable<IEntity>
    {
        /// <summary>
        /// The key.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        long Id { get; set; }

        /// <summary>
        /// Row version for optimistic locking.
        /// </summary>
        [ConcurrencyCheck]
        long RowVersion { get; set; }

        /// <summary>
        /// True, if the entity has not been saved.
        /// </summary>
        [NotMapped]
        bool IsTransient { get; }

        /// <summary>
        /// The method is called during deserialization of an object.
        /// </summary>
        /// <param name="context"></param>
        [OnDeserializing]
        void OnDeserializingMethod(StreamingContext context);

        /// <summary>
        /// The method is called immediately after deserialization of the object.
        /// </summary>
        /// <param name="context"></param>
        [OnDeserialized]
        void OnDeserializedMethod(StreamingContext context);

        /// <summary>
        /// The method is called before serialization of an object.
        /// </summary>
        /// <param name="context"></param>
        [OnSerializing]
        void OnSerializingMethod(StreamingContext context);

        /// <summary>
        /// The method is called after serialization of an object graph.
        /// </summary>
        /// <param name="context"></param>
        [OnSerialized]
        void OnSerializedMethod(StreamingContext context);

        /// <summary>
        /// Increments the <see cref="RowVersion"/> by one.
        /// </summary>
        void IncrementVersion();

        /// <summary>
        /// Clears the navigation properties.
        /// </summary>
        void ClearNavigationProperties();
    }
}
