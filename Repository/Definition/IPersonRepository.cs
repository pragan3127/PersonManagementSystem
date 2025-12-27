using PersonManagementSystem.Model;

namespace PersonManagementSystem.Repository.Definition
{
    public interface IPersonRepository
    {
        Task<Person> AddPersonAsync(Person p);
        Task<IList<Person>> GetAllPersonsAsync();
        Task<bool> DeletePersonAsync(int id);
        Task<Person> UpdatePersonAsync(int id, Person p);
    }
}
