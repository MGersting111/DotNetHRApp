using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}
    public DbSet<Employee> Employees { get; set; }
    public DbSet<WorkingHour> WorkingHours { get; set; }


protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Beispiel-Mitarbeiter
        var emp1 = new Employee { EmpId = 1, Firstname = "Max", Lastname = "Mustermann", Birthdate = new DateTime(1990, 5, 15) };
        var emp2 = new Employee { EmpId = 2, Firstname = "Erika", Lastname = "Schmidt", Birthdate = new DateTime(1985, 10, 20) };

        modelBuilder.Entity<Employee>().HasData(emp1, emp2);

        // Beispiel-Arbeitsstunden
        modelBuilder.Entity<WorkingHour>().HasData(
            new WorkingHour { Id = 1, EmpId = 1, Date = DateTime.Today, Hours = 8.5 },
            new WorkingHour { Id = 2, EmpId = 1, Date = DateTime.Today.AddDays(-1), Hours = 7.0 },
            new WorkingHour { Id = 3, EmpId = 2, Date = DateTime.Today, Hours = 6.0 }
        );
    }
}