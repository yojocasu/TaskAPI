using Application.Common.Interfaces.Task;
using Application.Common.Interfaces.TaskState;
using Application.Common.Interfaces.TaskType;
using Infrastructure.Persistence;
using Infrastructure.Repositories.Task;
using Infrastructure.Repositories.TaskState;
using Infrastructure.Repositories.TaskType;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<TasksDbContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<ITaskTypeRepository, TaskTypeRepository>();
            services.AddScoped<ITaskStateRepository, TaskStateRepository>();
            return services;
        }
    }
}
