using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PersonManagementSystem.Data;
using PersonManagementSystem.Model;
using PersonManagementSystem.Repository.Definition;

namespace PersonManagementSystem.Repository.Implementation
{
    public class PersonRepository : IPersonRepository
    {
        private readonly PersonDbContext db;
        public PersonRepository(PersonDbContext db)
        {
            this.db = db;
        }
        public  async Task<Person>AddPersonAsync(Person p)
        {
            try
            {
                Person exist= await this.db.TblPerson.FirstOrDefaultAsync(ob=>ob.Name.Equals(p.Name));
                if(exist!=null)
                {
                    throw new Exception("Person with the same name already exists");
                }
               EntityEntry<Person> p1=await this.db.TblPerson.AddAsync(p);
                await this.db.SaveChangesAsync();
                return p1.Entity;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            return null;
        }

       public async Task<bool> DeletePersonAsync(int id)
        {
            
            try
            {
                bool isDeleted = false;
                Person? exist = await this.db.TblPerson.FirstOrDefaultAsync(ob => ob.Id == id);
                if(exist != null)
                {
                    this.db.TblPerson.Remove(exist);
                  isDeleted=  await this.db.SaveChangesAsync()>0;
                   
                }
                return isDeleted;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            return false;
        }


        public async Task<IList<Person>>GetAllPersonsAsync()
        {
            try
            {
                var res = await this.db.TblPerson.ToListAsync();
                return res;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            return null;

        }

       public async Task<Person> UpdatePersonAsync(int id, Person p)
        {
            try
            {
                Person exist= await this.db.TblPerson.FirstOrDefaultAsync(ob=>ob.Id==id);
                if(exist!=null)
                {
                    exist.Name=p.Name;
                    exist.Address=p.Address;
                    exist.Age=p.Age;

                    this.db.TblPerson.Update(exist);
                    await this.db.SaveChangesAsync();
                }
                return exist;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            return null;
        }
    }
}
