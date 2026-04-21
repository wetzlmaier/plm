using EplusE.Inspire.DataAccess;
using EplusE.Inspire.DataAccess.EntityFramework;
using EplusE.Inspire.DataAccess.EntityFramework.Tests;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    public class TestRepositoryFactory : IRepositoryFactory
    {
        static TestRepositoryFactory()
        {
            DbContextHelper.Init();
        }

        public IRepository Create()
        {
            return new GenericRepository(DbContextManager.CreateContext());
        }
    }
}
