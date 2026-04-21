using System.ComponentModel.Composition;
using EplusE.Inspire.BusinessLogic.Validation;
using EplusE.Inspire.Common.ComponentModel.DataAnnotations;
using EplusE.Inspire.DomainModel;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Implementation for <see cref="IBusinessService"/>
    /// </summary>
    [Export(typeof(IBusinessService))]
    public class BusinessService : IBusinessService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BusinessService"/> class.
        /// </summary>
        public BusinessService()
        {
            DbImageSource.BusinessService = this;
        }

        /// <summary>
        /// <see cref="IBusinessService.Crud{T}"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ICrudService<T> Crud<T>() where T : Entity, new()
        {
            return new CrudService<T>(this);
        }

        /// <summary>
        /// <see cref="IBusinessService.Id{T}"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IIdService<T> Id<T>() where T : EntityWithBezeichnung, new()
        {
            return new IdService<T>(this);
        }

        /// <summary>
        /// <see cref="IBusinessService.Validation"/>
        /// </summary>
        /// <returns></returns>
        public IValidationService Validation()
        {
            return new ValidationService(new IValidator[] { new AnweisungValidator(this), new AnweisungstypValidator(this), 
                new ArbeitsplatzgruppeValidator(this), new AuspraegungValidator(this), new BaugruppeValidator(this), new BenutzerValidator(this), 
                new BauteilValidator(this), new BeschraenkungValidator(this), new BestellcodeValidator(this), new BildValidator(this), 
                new MerkmalsgruppeValidator(this), new NotizValidator(this), new ProduktValidator(this), new ProduktgruppeValidator(this), 
                new ProduktmerkmalValidator(this), new ProduktmerkmalZuordnungValidator(), new ProduktversionValidator(this), 
                new ProzessmodulValidator(this), new StatusValidator(this)});
        }

        /// <summary>
        /// <see cref="IBusinessService.Freigabe"/>
        /// </summary>
        /// <returns></returns>
        public IFreigabeService Freigabe()
        {
            return new FreigabeService(this);
        }

        /// <summary>
        /// <see cref="IBusinessService.Benutzer"/>
        /// </summary>
        /// <returns></returns>
        public IBenutzerService Benutzer()
        {
            return new BenutzerService(this);
        }

        /// <summary>
        /// <see cref="IBusinessService.Produkt"/>
        /// </summary>
        /// <returns></returns>
        public IProduktService Produkt()
        {
            return new ProduktService(this);
        }

        /// <summary>
        /// <see cref="IBusinessService.Variante"/>
        /// </summary>
        /// <returns></returns>
        public IVarianteService Variante()
        {
            return new VarianteService(this);
        }
    }
}
