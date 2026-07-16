using Application.Task.Commands.CreateTask;
using Application.Task.Commands.DeleteTask;
using Application.Task.Commands.UpdateTask;
using Application.Task.Queries.GetAll;
using Application.Task.Queries.GetTaskById;
using Application.Task.Queries.GetTasksByParentId;
using Application.Task.Queries.GetTasksByUserId;
using Application.TaskType.Commands.CreateTaskType;
using Application.TaskType.Commands.DeleteTaskType;
using Application.TaskType.Commands.UpdateTaskType;
using Application.TaskType.Queries.GetAll;
using Application.TaskType.Queries.GetById;
using Application.TastState.Commands.CreateTaskState;
using Application.TastState.Commands.DeleteTaskState;
using Application.TastState.Commands.UpdateTaskState;
using Application.TastState.Queries.GetAll;
using Application.TastState.Queries.GetById;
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
            AddScopedTask(services);
            AddScopedTaskType(services);
            AddScopedTaskState(services);
            return services;
        }

        private static void AddScopedTask(IServiceCollection services)
        {
            services.AddScoped<CreateTaskHandler>();
            services.AddScoped<DeleteTaskHandler>();
            services.AddScoped<UpdateTaskHandler>();
            services.AddScoped<GetAllHandler>();
            services.AddScoped<GetTaskByIdHandler>();
            services.AddScoped<GetTasksByParentIdHandler>();
            services.AddScoped<GetTasksByUserIdHandler>();
        }

        private static void AddScopedTaskType(IServiceCollection services)
        {
            services.AddScoped<CreateTaskTypeHandler>();
            services.AddScoped<DeleteTaskTypeHandler>();
            services.AddScoped<UpdateTaskTypeHandler>();
            services.AddScoped<GetAllTaskTypesHandler>();
            services.AddScoped<GetTaskTypeByIdHandler>();
        }

        private static void AddScopedTaskState(IServiceCollection services)
        {
            services.AddScoped<CreateTaskStateHandler>();
            services.AddScoped<DeleteTaskStateHandler>();
            services.AddScoped<UpdateTaskStateHandler>();
            services.AddScoped<GetAllTaskStatesHandler>();
            services.AddScoped<GetTaskStateByIdHandler>();
        }
    }
}
