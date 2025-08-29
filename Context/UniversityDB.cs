using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Context;

public class UniversityDB:DbContext
{
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=AUCE;Initial Catalog=UniversityDataBase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        base.OnConfiguring(optionsBuilder);
    }
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Dean> Deans { get; set; }
    public DbSet <Faculty> Faculties { get; set; }
    public DbSet <Department> Departments { get; set; }
}
