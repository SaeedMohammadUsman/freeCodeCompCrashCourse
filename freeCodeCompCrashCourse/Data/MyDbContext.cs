using freeCodeCompCrashCourse.Models;
using Microsoft.EntityFrameworkCore;

namespace freeCodeCompCrashCourse.Data
{
    public class MyDbContext : DbContext
    {
        
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }


        protected MyDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<ItemClient>().HasKey(ic =>
            new
            {
                ic.ItemId,
                ic.ClienId,

            }
            );

            modelBuilder.Entity<ItemClient>().HasOne(i => i.Item
            ).WithMany(ic=> ic.ItemClients ).HasForeignKey( i=> i.ItemId);

            modelBuilder.Entity<ItemClient>().HasOne(c => c.Client
           ).WithMany(ic => ic.ItemClients).HasForeignKey(c => c.ClienId);


            modelBuilder.Entity<SerialNumber>().HasData(
                new SerialNumber { Id = 10, Name = "MIC29", ItemId=14 }
                );

            modelBuilder.Entity<Item>().HasData(
               new Item { Id = 14, Name = "Khalid", Price = 900, SerialNumberId = 10 }
               );


            modelBuilder.Entity<Category>().HasData(
              new Category { Id= 1, Name= "Mob" },
              new Category { Id = 2, Name = "Com" },
              new Category { Id = 3, Name = "Tab" }


              );
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Item> Items { get; set; }

        public DbSet<SerialNumber> SerialNumbers { get; set; }
        public DbSet <Category> Categories { get; set; }

        public DbSet <Client> clients { get; set; }
        public DbSet <ItemClient> ItemClients { get; set; }
        

    }
}
