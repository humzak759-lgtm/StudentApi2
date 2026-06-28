using Microsoft.EntityFrameworkCore;
//Is se hum Entity Framework ki classes use kar sakte hain.
using StudentApi2.Models.Entities;
//Is se hum Student model ko use karte hain.

namespace StudentApi2.Models
{
    //Hamari class Entity Framework ki DbContext se inherit kar rahi hai aur ye database ko manage karegi
    public class AppDbContext : DbContext
    {
        //Ye database ki settings receive karta hai jo baad me Program.cs se aayengi.
        //Constructor
        public AppDbContext(DbContextOptions<AppDbContext> Options) 
            : base(Options)
        {

        }
        //Student → Hamari model class
//Students → SQL Server me banne wali table
            public DbSet<Student> Students { get; set; }

        }       
    }
