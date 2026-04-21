namespace EplusE.Inspire.DataAccess.EntityFramework
{
    public interface IDbContextBuilder<out T> where T : ExtendedDbContext
    {
        T BuildDbContext();
    }
}
