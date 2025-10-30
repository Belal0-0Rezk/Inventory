using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1.Data
{
    public  class MyDbcontext:DbContext
    {
        public MyDbcontext(){}
        public MyDbcontext(DbContextOptions options):base (options) {}
        public DbSet<User> User { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Supplier> Supplier { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-K5NGEGR;Initial Catalog=Inventory;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
