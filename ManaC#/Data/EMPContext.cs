using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Model;
namespace TaskManagement.Data
{
    public class EMPContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM164-LAB3\\SQLEXPRESS;Initial Catalog=TaskManag;Integrated Security=True;Trust Server Certificate=True");
        }

    }
}
