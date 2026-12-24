using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HR_MS.Infrastructure.Context
{
    internal class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        //public DbSet<EmployeeDetailsDto> EmployeeDetails { get; set; }
        //public DbSet<Department> Departments { get; set; }
        //public DbSet<Designation> Designations { get; set; }

    }
}
