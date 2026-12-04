using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagment.Data.Entities;

namespace EmployeeLeaveManagment.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
