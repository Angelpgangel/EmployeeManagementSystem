using EmployeeManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManager.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
}
