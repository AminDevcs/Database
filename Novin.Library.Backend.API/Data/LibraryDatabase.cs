using Microsoft.EntityFrameworkCore;
using Novin.Library.Backend.API.Entities;

namespace Novin.Library.Backend.API.Data
{
    public class LibraryDatabase:DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        public LibraryDatabase(DbContextOptions options)
            :base(options)
        {
            
        }
    }
}
