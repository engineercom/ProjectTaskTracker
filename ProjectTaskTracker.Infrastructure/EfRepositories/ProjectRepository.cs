
using Microsoft.EntityFrameworkCore;
using ProjectTaskTracker.Application.Abstract;
using ProjectTaskTracker.Domain;
using ProjectTaskTracker.Infrastructure.Data;

namespace ProjectTaskTracker.Infrastructure.EfRepositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    private readonly AppDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    public ProjectRepository(AppDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }
    public async Task<List<Project>> GetProjectsWithTasksAsync()
    {
       return await _context.Projects
            .Include(p => p.TaskItems)
            .ToListAsync();
    }
}
