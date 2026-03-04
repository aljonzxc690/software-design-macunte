using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using static lab6.Form1;
namespace lab6
{
    internal class BookstoreContext : DbContext
    {
            public DbSet<Book> Books { get; set; }
            public DbSet<Author> Authors { get; set; }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=BookstoreDb;Trusted_Connection=True");
            }
        
    }
}
