using System.ComponentModel.DataAnnotations;

namespace PersonManagementSystem.Model
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address{ get; set; }
        public int Age { get; set; }
    }
}
