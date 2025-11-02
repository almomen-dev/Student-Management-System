using Microsoft.EntityFrameworkCore;
using StudentManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.DAL
{
    public class StudentManagementDbContext : DbContext
    {

        public StudentManagementDbContext(DbContextOptions<StudentManagementDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }

    }
}
