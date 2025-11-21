using System.Xml.Serialization;

namespace AirportConsoleApp
{
    public class Passenger
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Email { get; set; }
        private string Password { get; set; }
        public DateTime TimeOfCreation { get; set; }
        public DateTime TimeOfModification { get; set; }

        public Passenger(string name, string surname, DateOnly dateOfBirth, string email, string password, DateTime timeOfModification)
        {
            this.Id = Guid.NewGuid();
            this.Name = name;
            this.Surname = surname;
            this.DateOfBirth = dateOfBirth;
            this.Email = email;
            this.Password = password;
            this.TimeOfCreation = DateTime.Now;
            this.TimeOfModification = timeOfModification;
        }

        public string GetPassword()
        {
            return this.Password;
        }

        public void PrintPassenger()
        {
            Console.WriteLine($"{Name} {Surname} {DateOfBirth}");
        }
    }
}
