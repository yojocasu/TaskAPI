using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using TaskEntity = Domain.Entities.Task;

namespace Infrastructure.Persistence
{
    public class TasksDbContext : DbContext
    {
        public TasksDbContext(DbContextOptions<TasksDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<TaskType> TaskTypes { get; set; }
        public DbSet<TaskState> TaskStates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Parent-child (self-reference) configuration
            modelBuilder.Entity<TaskEntity>()
                .HasOne(t => t.Parent)
                .WithMany(p => p.Children)
                .HasForeignKey(t => t.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Task -> TaskType
            modelBuilder.Entity<TaskEntity>()
                .HasOne(t => t.Type)
                .WithMany()
                .HasForeignKey(t => t.TypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Task -> TaskState
            modelBuilder.Entity<TaskEntity>()
                .HasOne(t => t.State)
                .WithMany()
                .HasForeignKey(t => t.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskType>().HasData(
                new TaskType { Id = 1, Name = "Bug", Description="New bug found" },
                new TaskType { Id = 2, Name = "Feature", Description="Feature to develop" },
                new TaskType { Id = 3, Name = "Improvement", Description="Improve code quality" }
            );
 
            modelBuilder.Entity<TaskState>().HasData(
                new TaskState { Id = 1, Name = "New", Description="New task" },
                new TaskState { Id = 2, Name = "In Progress", Description="Task is being worked on" },
                new TaskState { Id = 3, Name = "Completed", Description="Task is completed" }
            );
        }
    }
}