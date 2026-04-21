namespace EplusE.Inspire.DataAccess.EntityFramework.Tests
{
    public static class DbContextHelper
    {
        private static bool _initialized;

        public static void Init()
        {
            if (_initialized ) 
                return;

            lock (typeof(DbContextHelper))
            {
                if (_initialized) 
                    return;

                DbContextManager.Init(new[] { "EplusE.Inspire.DomainModel", "EplusE.Inspire.DomainModel.EntityFramework", "EplusE.Inspire.DataAccess.EntityFramework.Tests" }, true);
                _initialized = true;
            }
        }
    }
}
