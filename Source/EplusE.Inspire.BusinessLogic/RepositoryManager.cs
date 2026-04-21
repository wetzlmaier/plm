using System.Reflection;
using EplusE.Inspire.DataAccess;

namespace EplusE.Inspire.BusinessLogic
{
    internal static class RepositoryManager
    {
        private static volatile IRepositoryFactory _instance;

        public static IRepositoryFactory Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(RepositoryManager))
                    {
                        if (_instance == null)
                        {
                            Assembly assembly=Assembly.Load("EplusE.Inspire.DataAccess.EntityFramework");
                            _instance = (IRepositoryFactory)assembly.CreateInstance("EplusE.Inspire.DataAccess.EntityFramework.RepositoryFactory");
                        }
                    }
                }

                return _instance;
            }
            internal set { _instance = value; }
        }
    }
}
