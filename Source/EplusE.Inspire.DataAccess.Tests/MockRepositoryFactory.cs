namespace EplusE.Inspire.DataAccess.Tests
{
    public class MockRepositoryFactory : IRepositoryFactory
    {
        private readonly MockRepository _repository;

        public MockRepositoryFactory()
        {
            _repository=new MockRepository();
        }

        public IRepository Create()
        {
            _repository.IsDisposed = false;
            return _repository;
        }
    }
}
