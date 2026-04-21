using System;
using System.Collections.Generic;
using System.Linq;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Logging;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Implementation for <see cref="IProduktService"/>
    /// </summary>
    public class ProduktService : IProduktService
    {
        private readonly BusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProduktService"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public ProduktService(BusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IProduktService.CreateProdukt"/>
        /// </summary>
        /// <returns></returns>
        public Produkt CreateProdukt()
        {
            var produkt = _businessService.Crud<Produkt>().Create();
            var version = _businessService.Crud<Produktversion>().Create();
            version.Nummer = 1;
            version.Kommentar = "Initialversion";

            produkt.Produktversionen.Add(version);
            var status = _businessService.Freigabe().CreateStatusverlauf(FreigabeStatus.InBearbeitung);
            status.Kommentar = status.Status.Bezeichnung;
            //status.Produktversion = version;
            version.Statusverlauf.Add(status);

            return produkt;
        }

        /// <summary>
        /// <see cref="IProduktService.CreateProduktversion"/>
        /// </summary>
        /// <param name="produkt"></param>
        /// <returns></returns>
        public Produktversion CreateProduktversion(Produkt produkt)
        {
            if (produkt == null)
                throw new ArgumentNullException("produkt");

            try
            {
                Logger.Write(new DebugLogEntry("ProduktService.CreateProduktversion creates new version for product '{0}'.", produkt.Id));

                var version = _businessService.Crud<Produktversion>().Create();
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Produktversion> query = repository.GetQuery<Produktversion>();
                    version.Nummer = (from v in query where v.ProduktId == produkt.Id select v.Nummer).Max() + 1;
                    version.Produkt = produkt;

                    Logger.Write(new DebugLogEntry("ProduktService.CreateProduktversion returns entity '{0}'.", version));
                    return version;
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IProduktService.ExistsWithNummer"/>
        /// </summary>
        /// <param name="nummer"></param>
        /// <returns></returns>
        public bool ExistsWithNummer(string nummer)
        {
            return LoadByNummer(nummer) != null;
        }

        /// <summary>
        /// <see cref="IProduktService.LoadByNummer"/>
        /// </summary>
        /// <param name="nummer"></param>
        /// <returns></returns>
        public Produkt LoadByNummer(string nummer)
        {
            if (string.IsNullOrEmpty(nummer))
                throw new ArgumentNullException("nummer");

            try
            {
                Logger.Write(new DebugLogEntry("ProduktService.LoadByNummer loads entity with nummer '{0}'.", nummer));

                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Produkt> query = repository.GetQuery<Produkt>();
                    var result = (from p in query where p.Nummer == nummer select p).SingleOrDefault();
                    Logger.Write(new DebugLogEntry("ProduktService.LoadByNummer returns entity '{0}'.", result));
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IProduktService.VersionExists"/>
        /// </summary>
        /// <param name="produkt"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public bool VersionExists(Produkt produkt, int version)
        {
            return LoadVersion(produkt, version) != null;
        }

        /// <summary>
        /// <see cref="IProduktService.LoadVersion"/>
        /// </summary>
        /// <param name="produkt"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public Produktversion LoadVersion(Produkt produkt, int version)
        {
            if (produkt == null)
                throw new ArgumentNullException("produkt");

            try
            {
                Logger.Write(new DebugLogEntry("ProduktService.LoadVersion load version '{1}' version for product '{0}'.", produkt.Id, version));

                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Produktversion> query = repository.GetQuery<Produktversion>();
                    var ver = (from v in query where v.ProduktId == produkt.Id && v.Nummer == version select v).SingleOrDefault();

                    Logger.Write(new DebugLogEntry("ProduktService.LoadVersion returns entity '{0}'.", ver));
                    return ver;
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IProduktService.LoadAllAnweisungen(Produktversion, EntityView{Anweisung})"/>
        /// </summary>
        /// <param name="version"></param>
        /// <param name="view"> </param>
        /// <returns></returns>
        public IList<Anweisung> LoadAllAnweisungen(Produktversion version, EntityView<Anweisung> view)
        {
            if (version == null)
                throw new ArgumentNullException("version");

            return LoadAllAnweisungen(version, view);
        }

        /// <summary>
        /// <see cref="IProduktService.LoadAllAnweisungen(long, EntityView{Anweisung})"/>
        /// </summary>
        /// <param name="versionId"></param>
        /// <param name="view"> </param>
        /// <returns></returns>
        public IList<Anweisung> LoadAllAnweisungen(long versionId, EntityView<Anweisung> view)
        {
            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Anweisung> query = repository.GetQuery<Anweisung>();
                    query = BusinessHelper.ApplyView(query, view);
                    return BusinessHelper.CreateResult(from c in query where c.ProduktversionId == versionId select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IProduktService.LoadAllBeschraenkungen(Produktversion)"/>
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public IList<Beschraenkung> LoadAllBeschraenkungen(Produktversion version)
        {
            if (version == null)
                throw new ArgumentNullException("version");

            return LoadAllBeschraenkungen(version.Id);
        }

        /// <summary>
        /// <see cref="IProduktService.LoadAllBeschraenkungen(long)"/>
        /// </summary>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public IList<Beschraenkung> LoadAllBeschraenkungen(long versionId)
        {
            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Beschraenkung> query = repository.GetQuery<Beschraenkung>();
                    return BusinessHelper.CreateResult(from c in query where c.ProduktversionId == versionId select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }

        /// <summary>
        /// <see cref="IProduktService.LoadAnweisungByBezeichnung"/>
        /// </summary>
        /// <param name="version"></param>
        /// <param name="bezeichnung"></param>
        /// <returns></returns>
        public Anweisung LoadAnweisungByBezeichnung(Produktversion version, string bezeichnung)
        {
            if (version == null)
                throw new ArgumentNullException("version");

            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    IObjectQuery<Anweisung> query = repository.GetQuery<Anweisung>();
                    return BusinessHelper.CreateSingleOrDefaultResult(from c in query where c.ProduktversionId == version.Id && c.Bezeichnung == bezeichnung select c);
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }
    }
}
