using System;
using System.Globalization;

namespace AirportConsoleApp
{
    public class Helper
    {
        public static string CheckStringInput(string input)
        {
            while (true)
            {
                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Neispravan unos!\nPokušajte ponovno: ");
                else return input;
                input = Console.ReadLine();
            }
        }
        public static DateTime CheckDateInput(string input)
        {
            while (true)
            {
                if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    if (date.Date > DateTime.Today)
                        Console.WriteLine("Neispravan unos, datum ne smije biti u budućnosti!\nUnesite datum: ");
                    else return date;
                    return date;
                }
                else Console.WriteLine("Neispravan format!\nUnesite datum (yyyy-MM-dd): ");
                input = Console.ReadLine();
            }
        }
        
        
    }
}
