using System;
using System.Collections.Generic;
using EplusE.Inspire.Common.Collections.Generic;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic
{
    /// <summary>
    /// Implementation of the approval service.
    /// </summary>
    public class FreigabeService : IFreigabeService
    {
        private readonly IBusinessService _businessService;
        private readonly IDictionary<FreigabeStatus, Status> _status;

        /// <summary>
        /// Initializes a new instance of the <see cref="FreigabeService"/> class.
        /// </summary>
        /// <param name="businessService"></param>
        public FreigabeService(IBusinessService businessService)
        {
            _businessService = businessService;
            _status = new Dictionary<FreigabeStatus, Status>();
            Status = new ReadOnlyDictionary<FreigabeStatus, Status>(_status);
            EnsureStatusValues();
        }

        private void EnsureStatusValues()
        {
            foreach (var value in Enum.GetValues(typeof(FreigabeStatus)))
            {
                var name = Enum.GetName(typeof(FreigabeStatus), value);
                var status = _businessService.Id<Status>().LoadById(name);
                if (status == null)
                {
                    status = _businessService.Id<Status>().Create();
                    status.Bezeichnung = name;
                    _businessService.Crud<Status>().Save(status);
                }
                _status.Add((FreigabeStatus)value, status);
            }
        }

        /// <summary>
        /// <see cref="IFreigabeService.Status"/>
        /// </summary>
        public IDictionary<FreigabeStatus, Status> Status { get; private set; }

        /// <summary>
        /// <see cref="IFreigabeService.CreateStatusverlauf"/>
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public Statusverlauf CreateStatusverlauf(FreigabeStatus status)
        {
            Statusverlauf verlauf = _businessService.Crud<Statusverlauf>().Create();
            verlauf.Datum = DateTime.Now;
            verlauf.Status = Status[status];
            verlauf.Benutzer = _businessService.Benutzer().LoadCurrentBenutzer();
            return verlauf;
        }
    }
}
