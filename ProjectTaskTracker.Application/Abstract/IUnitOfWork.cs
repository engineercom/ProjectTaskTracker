

namespace ProjectTaskTracker.Application.Abstract;

public interface IUnitOfWork
{
    public Task<int> SaveChangesAsync();
}
