using System;
using System.Collections.Generic;
using System.Linq;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Business service for <see cref="Variante"/> management.
    /// </summary>
    public class VarianteService : IVarianteService
    {
        private IBusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="VarianteService"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public VarianteService(IBusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IVarianteService.LoadAllAuspraegungen(Produktmerkmal)"/>
        /// </summary>
        /// <param name="produktmerkmal"></param>
        /// <returns></returns>
        public IList<Auspraegung> LoadAllAuspraegungen(Produktmerkmal produktmerkmal)
        {
            if (produktmerkmal == null)
                throw new ArgumentNullException("produktmerkmal");

            return LoadAllAuspraegungen(produktmerkmal.Id);
        }

        /// <summary>
        /// <see cref="IVarianteService.LoadAllAuspraegungen(long)"/>
        /// </summary>
        /// <param name="produktmerkmalId"></param>
        /// <returns></returns>
        public IList<Auspraegung> LoadAllAuspraegungen(long produktmerkmalId)
        {
            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Auspraegung> query = repository.GetQuery<Auspraegung>();
                    //query = BusinessHelper.ApplyView(query, new EntityView<Auspraegung>(a=>a.Produktmerkmal));
                    return BusinessHelper.CreateResult(from c in query where c.ProduktmerkmalId == produktmerkmalId select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IVarianteService.LoadAuspraegungByBezeichnung"/>
        /// </summary>
        /// <param name="produktmerkmal"></param>
        /// <param name="bezeichnung"></param>
        /// <returns></returns>
        public Auspraegung LoadAuspraegungByBezeichnung(Produktmerkmal produktmerkmal, string bezeichnung)
        {
            if (produktmerkmal == null)
                throw new ArgumentNullException("produktmerkmal");

            if (string.IsNullOrEmpty(bezeichnung))
                throw new ArgumentNullException("bezeichnung");

            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Auspraegung> query = repository.GetQuery<Auspraegung>();
                    return BusinessHelper.CreateSingleOrDefaultResult(from c in query where c.ProduktmerkmalId == produktmerkmal.Id && c.Bezeichnung == bezeichnung select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IVarianteService.LoadAuspraegungByBestellcode"/>
        /// </summary>
        /// <param name="produktmerkmal"></param>
        /// <param name="bestellcode"></param>
        /// <returns></returns>
        public Auspraegung LoadAuspraegungByBestellcode(Produktmerkmal produktmerkmal, string bestellcode)
        {
            if (produktmerkmal == null)
                throw new ArgumentNullException("produktmerkmal");

            if (string.IsNullOrEmpty(bestellcode))
                throw new ArgumentNullException("bestellcode");

            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Auspraegung> query = repository.GetQuery<Auspraegung>();
                    return BusinessHelper.CreateSingleOrDefaultResult(from c in query where c.ProduktmerkmalId == produktmerkmal.Id && c.Bestellcode == bestellcode select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }
    }
}
