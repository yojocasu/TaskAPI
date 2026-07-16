using Application.Task.Commands.CreateTask;
using Application.Task.Commands.DeleteTask;
using Application.Task.Commands.UpdateTask;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<CreateTaskHandler>();
            services.AddScoped<DeleteTaskHandler>();
            services.AddScoped<UpdateTaskHandler>();   
            return services;
        }
    }
}
