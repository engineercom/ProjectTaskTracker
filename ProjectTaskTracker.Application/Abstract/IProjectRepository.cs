


using ProjectTaskTracker.Domain;

namespace ProjectTaskTracker.Application.Abstract;

public interface IProjectRepository:IRepository<Project>
{
    public Task<List<Project>> GetProjectsWithTasksAsync();
}
