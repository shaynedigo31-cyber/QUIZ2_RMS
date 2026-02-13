using Microsoft.EntityFrameworkCore;
using RMS.Domain.Models;

namespace RMS.Infrastructure
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        
        public AppDBContext() : base()
        {
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {


            if (!optionsBuilder.IsConfigured)
            {
                // Replace with your actual SQL Server connection string
                //optionsBuilder.UseSqlServer("Server=SQL(localdb);Database=AppDB;User Id=your_user;Password=your_password;");
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect " +
                    "Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
            }

        }

        public DbSet<Equipment> Equipment { get; set; }
    }
}
