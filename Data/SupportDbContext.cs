
using Microsoft.EntityFrameworkCore;
using SupportTickets.Models;

namespace SupportTickets.Data;

public class SupportDbContext : DbContext
{
    public SupportDbContext(DbContextOptions<SupportDbContext> options)
        : base(options)
    {
    }

    public DbSet<Executor> Executors => Set<Executor>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Executor>().HasData(
            new Executor
            {
                Id = 1,
                Name = "Иван Петров",
                Specialization = "Компьютерная техника"
            },
            new Executor
            {
                Id = 2,
                Name = "Анна Смирнова",
                Specialization = "Сетевое оборудование"
            },
            new Executor
            {
                Id = 3,
                Name = "Алексей Иванов",
                Specialization = "Программное обеспечение"
            }
        );

        modelBuilder.Entity<Ticket>().HasData(
            new Ticket
            {
                Id = 1,
                Topic = "Настройка компьютера",
                Priority = TicketPriority.Normal,
                ExecutorId = 1,
                Start = new DateTime(2026, 12, 15, 9, 0, 0, DateTimeKind.Utc),
                End = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ticket
            {
                Id = 2,
                Topic = "Проверка сетевого оборудования",
                Priority = TicketPriority.High,
                ExecutorId = 2,
                Start = new DateTime(2026, 12, 15, 11, 0, 0, DateTimeKind.Utc),
                End = new DateTime(2026, 12, 15, 12, 30, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Executor)
            .WithMany(e => e.Tickets)
            .HasForeignKey(t => t.ExecutorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .Property(t => t.Priority)
            .HasConversion<string>();
    }
}
