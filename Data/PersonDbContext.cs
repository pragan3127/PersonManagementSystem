using Microsoft.EntityFrameworkCore;
using PersonManagementSystem.Model;

namespace PersonManagementSystem.Data
{
    public class PersonDbContext :DbContext
    {
        public PersonDbContext(DbContextOptions<PersonDbContext> op) :base(op)
        {
            
        }
        public DbSet<Person> TblPerson { get; set; }
    }
}
