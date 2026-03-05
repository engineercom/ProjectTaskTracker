using Microsoft.EntityFrameworkCore;
using ProjectTaskTracker.Application.Abstract;
using ProjectTaskTracker.Infrastructure.Data;
using ProjectTaskTracker.Infrastructure.EfRepositories;

namespace ProjectTaskTracker.API.Extensions;

public static class AddApiDI
{
    public static IServiceCollection AddScopedApi(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => {
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;    
    }
}
