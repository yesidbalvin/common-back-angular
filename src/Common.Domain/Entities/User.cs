using Common.Domain.Dto;

namespace Common.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string FullName { get{ return $"{Name} {LastName}"; } }

        private User(Guid id, int age, string name, string lastName)
        {
            Id = id;
            Age = age;
            Name = name;
            LastName = lastName;
        }
        public static User Create(Guid id, int age, string name, string lastName)
        {
            return new User(id, age, name, lastName);
        }

        public static User FromDto(UserDto userDto)
        {
            return new User(userDto.Id, userDto.Age, userDto.Name, userDto.LastName);
        }
    }
}
