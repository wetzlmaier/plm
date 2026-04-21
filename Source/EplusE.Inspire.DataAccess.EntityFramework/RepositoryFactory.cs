namespace EplusE.Inspire.DataAccess.EntityFramework
{
    public class RepositoryFactory: IRepositoryFactory
    {
        static RepositoryFactory()
        {
            DbContextManager.Init(new[] { "EplusE.Inspire.DomainModel", "EplusE.Inspire.DomainModel.EntityFramework" }, false);
        }

        public IRepository Create()
        {
            return new GenericRepository(DbContextManager.CreateContext());
        }
    }
}
