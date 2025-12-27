using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonManagementSystem.Dto;
using PersonManagementSystem.Helper;
using PersonManagementSystem.Model;
using PersonManagementSystem.Repository.Definition;

namespace PersonManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonRepository repo;

        public PersonController(IPersonRepository repo)
        {
            this.repo = repo;
        }

        [HttpPost("add")]

        public async Task<IActionResult> AddPerson([FromBody] Person person)
        {
            Person per = await this.repo.AddPersonAsync(person);
            return per != null ? Ok(ApiResponse<Person>.Success("Person Added Successfully", per)) :
                BadRequest(ApiResponse<string>.Failure("Person not Added"));
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllPersons()
        {
            IList<Person> persons = await this.repo.GetAllPersonsAsync();
           return persons.Count>0 ? Ok(ApiResponse<IList<Person>>.Success("Persons Retrieved Successfully", persons)) :
                NotFound(ApiResponse<string>.Failure("No Persons Found"));
        }

        [HttpGet("getById/{id}")]

        public async Task<IActionResult> GetPersonById(int id)
        {
            var lists = await this.repo.GetAllPersonsAsync();
            var person = lists.FirstOrDefault(p => p.Id == id);
            return person != null ? Ok(ApiResponse<Person>.Success("Person Retrieved Successfully", person)) :
                BadRequest(ApiResponse<string>.Failure("Person not Found"));
        }   

        [HttpPut("update/{id}")]

        public async Task<IActionResult> UpdatePerson(int id, [FromBody] PersonDto person)
        {
            Person update = new Person
            {
                Name = person.Name,
                Address = person.Address,
                Age = person.Age
            };
            var res = await this.repo.UpdatePersonAsync(id, update);
            return res != null ? Ok(ApiResponse<Person>.Success("Person Updated Successfully", res)) :
                NotFound(ApiResponse<string>.Failure("Person not Found"));
        }

        [HttpDelete("delete/{id}")]

        public async Task<IActionResult> DeletePerson(int id)
        {
            bool isDeleted = await this.repo.DeletePersonAsync(id);
            return isDeleted ? Ok(ApiResponse<int>.Success("Person Deleted Successfully", id))
                : BadRequest(ApiResponse<string>.Failure("Person not Found"));
        }

        [HttpGet("getByName/{name}")]

        public async Task<IActionResult> GetPersonByName(string name)
        {
            var lists = await this.repo.GetAllPersonsAsync();
            var person = lists.FirstOrDefault(p => p.Name == name);
            return person != null ? Ok(ApiResponse<Person>.Success("Person Retrieved Successfully", person)) :
                BadRequest(ApiResponse<string>.Failure("Person not Found"));
        }
    }
}
