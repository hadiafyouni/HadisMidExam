using HadisDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HadisDAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> students { get; set; }
        public DbSet<Semester> semesters { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Course> courses { get; set; }
    }
}
