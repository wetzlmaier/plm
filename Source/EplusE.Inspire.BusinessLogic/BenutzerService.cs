using System;
using System.Data.Objects;
using System.Linq;
using System.Security.Principal;
using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Business service for user management.
    /// </summary>
    public class BenutzerService : IBenutzerService
    {
        private readonly BusinessService _businessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BenutzerService"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public BenutzerService(BusinessService businessService)
        {
            _businessService = businessService;
        }

        /// <summary>
        /// <see cref="IBenutzerService.CreateBenutzer"/>
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Benutzer CreateBenutzer(string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentNullException("name");

            Benutzer benutzer = _businessService.Crud<Benutzer>().Create();
            benutzer.Name = name;
            benutzer.Passwort = name;
            return benutzer;
        }

        /// <summary>
        /// <see cref="IBenutzerService.LoadCurrentBenutzer"/>
        /// </summary>
        /// <returns></returns>
        public Benutzer LoadCurrentBenutzer()
        {
            var identity = WindowsIdentity.GetCurrent();
            var name = identity == null ? "Anonymous" : identity.Name;
            var benutzer = LoadBenutzer(name);

            if (benutzer == null)
            {
                benutzer = CreateBenutzer(name);
                _businessService.Crud<Benutzer>().Save(benutzer);
            }

            return benutzer;
        }

        /// <summary>
        /// <see cref="IBenutzerService.LoadBenutzer"/>
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Benutzer LoadBenutzer(string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentNullException("name");

            try
            {
                using (IRepository repository = RepositoryManager.Instance.Create())
                {
                    var query = repository.GetQuery<Benutzer>();
                    query.MergeOption = MergeOption.NoTracking;
                    return (from b in query where b.Name == name select b).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ExceptionHelper.HandleException(ex);
            }
        }
    }
}
