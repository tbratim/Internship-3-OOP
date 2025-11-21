using System.Net.Mail;
using System.Text.RegularExpressions;

namespace AirportConsoleApp
{
    internal class PassengerService
    {
        public static bool IsValidEmail(string email)
        {
            email = email.Trim();
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var address = new MailAddress(email);
            }
            catch
            {
                return false;
            }
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Lozinka ne smije biti prazna.");
                return false;
            }
            if (Regex.IsMatch(password, @"\s"))
            {
                Console.WriteLine("Lozinka ne smije sadržavati razmak.");
                return false;
            }
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                Console.WriteLine("Lozinka mora sadržavati barem jedno veliko slovo.");
                return false;
            }
            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                Console.WriteLine("Lozinka mora sadržavati barem jedno malo slovo.");
                return false;
            }
            if (!Regex.IsMatch(password, @"\d"))
            {
                Console.WriteLine("Lozinka mora sadržavati barem jednu znamenku.");
                return false;
            }
            return true;
        }
        public static void RegisterPassenger(List<Passenger> listOfPassengers)
        {
            Console.Clear();
            Console.WriteLine("REGISTRACIJA PUTNIKA");
            Console.WriteLine("Ime: ");
            var name = Helper.CheckStringInput(Console.ReadLine());
            Console.WriteLine("Prezime: ");
            var surname = Helper.CheckStringInput(Console.ReadLine());
            Console.WriteLine("Datum rođenja (yyyy-MM-dd): ");
            var dateOfBirth = Helper.CheckDateInput(Console.ReadLine());
            var dateOnlyOfBirth = DateOnly.FromDateTime(dateOfBirth);

            Console.WriteLine("Email: ");
            var email = Console.ReadLine();
            while (true)
            {
                if (!IsValidEmail(email))
                {
                    Console.WriteLine("Neispravan email. Pokušajte ponovno: ");
                    email = Console.ReadLine();
                    continue;
                }
                if (EmailExists(email, listOfPassengers))
                {
                    Console.WriteLine("Email već postoji/korišten. Pokušajte ponovno: ");
                    email = Console.ReadLine();
                    continue;
                }
                break;
            }

            Console.WriteLine("Lozinka (min. 8 znakova, velika i mala slova, brojevi): ");
            var password = Console.ReadLine();
            while (!IsValidPassword(password))
            {
                Console.WriteLine("Lozinka: ");
                password = Console.ReadLine();
            }
            var timeOfModification = DateTime.Now;

            Passenger passenger = new Passenger(name, surname, dateOnlyOfBirth, email, password, timeOfModification);
            listOfPassengers.Add(passenger);
            Console.WriteLine("Uspješna registracija!");
        }

        public static bool EmailExists(string input, List<Passenger> passengers)
        {
            foreach (var passenger in passengers)
                if (passenger.Email == input) return true;
            return false;
        }

        public static bool IsCorrectPassword(string emailInput, string passwordInput, List<Passenger> passengers)
        {
            var passenger = passengers.FirstOrDefault(p => p.Email == emailInput);
            if (passenger == null) return false;
            else
            {
                string password = passenger.GetPassword();
                if (password == passwordInput)
                    return true;
            }
            return false;
        }

        public static void LogInPasssenger(List<Passenger> passengers)
        {
            bool correctLogin = false;
            do
            {
                Console.Clear();
                Console.WriteLine("LOGIN");
                Console.WriteLine("Email: ");
                var email = Console.ReadLine();
                while (!IsValidEmail(email))
                {
                    Console.WriteLine("Neispravan email. Pokušajte ponovno: ");
                    email = Console.ReadLine();
                }
                while (!EmailExists(email, passengers))
                {
                    Console.WriteLine("Email ne postoji. Pokušajte ponovno: "); //drukciji msg
                    email = Console.ReadLine();
                }
                Console.WriteLine("Lozinka: ");
                var password = Console.ReadLine();
                //isvalidpassword?
                if (!IsCorrectPassword(email, password, passengers))
                {
                    Console.WriteLine("Netočna lozinka!");
                }
                else correctLogin = true;
            }
            while(!correctLogin);
            Console.WriteLine("Uspješna prijava!\n");
        }
    }
}
