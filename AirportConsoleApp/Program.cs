namespace AirportConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("UPRAVLJANJE AERODROMOM - Konzolna aplikacija");
            var mainMenuChoice = "";
            do
            {
                Console.WriteLine("Glavni izbornik:\n1 - Putnici\n2 - Letovi\n3 – Avioni\n4 – Posada\n0 – Izlaz iz programa");
                mainMenuChoice = Console.ReadLine().Trim();
                Console.WriteLine("Odabir {0}", mainMenuChoice);
                switch (mainMenuChoice)
                {
                    case "1":
                        Console.WriteLine("Putnici");
                        PassengerMenu();
                        break;
                    case "2":
                        Console.WriteLine("Letovi");
                        FlightsMenu();
                        break;
                    case "3":
                        Console.WriteLine("Avioni");
                        PlanesMenu();
                        break;
                    case "4":
                        Console.WriteLine("Posada");
                        CrewMenu();
                        break;
                    default:
                        if (mainMenuChoice != "0")
                            Console.WriteLine("Neispravan unos!");
                        break;
                }
            }
            while (mainMenuChoice != "0");
            Console.WriteLine("Izlaz iz programa...");
        }
        static void PassengerMenu()
        {
            var passengerMenuChoice = "";
            do
            {
                Console.WriteLine("1 - Registracija\n2 - Prijava\n0 - Povratak na prethodni izbornik");
                passengerMenuChoice = Console.ReadLine().Trim();
                switch (passengerMenuChoice)
                {
                    case "1":
                        Console.WriteLine("Registracija");
                        break;
                    case "2":
                        Console.WriteLine("Prijava");
                        //unos email-a i lozinke
                        var loginMenuChoice = "";
                        do
                        {
                            Console.WriteLine("1 - Prikaz svih letova\n2 - Odabir leta\n3 - Pretraživanje letova\n4 - Otkazivanje leta\n0 - Povratak na prethodni izbornik");
                            loginMenuChoice = Console.ReadLine().Trim();
                            switch (loginMenuChoice)
                            {
                                case "1":
                                    Console.WriteLine("Prikaz svih letova");
                                    break;
                                case "2":
                                    Console.WriteLine("Odabir leta");
                                    break;
                                case "3":
                                    Console.WriteLine("Pretraživanje letova");
                                    break;
                                case "4":
                                    Console.WriteLine("Otkazivanje leta");
                                    break;
                                default:
                                    if (loginMenuChoice != "0")
                                        Console.WriteLine("Neispravan unos!");
                                    break;
                            }
                        }
                        while (loginMenuChoice != "0");
                        break;
                    default:
                        if (passengerMenuChoice != "0")
                            Console.WriteLine("Neispravan unos!");
                        break;
                }

            }
            while (passengerMenuChoice != "0");
        }
        static void FlightsMenu()
        {
            var flightsMenuChoice = "";
            do
            {
                Console.WriteLine("1 - Prikaz svih letova\n2 - Dodavanje leta\n3 - Pretraživanje letova\n4 - Uređivanje leta\n5 - Brisanje leta\n0 - Povratak na prethodni izbornik");
                flightsMenuChoice = Console.ReadLine().Trim();
                switch (flightsMenuChoice)
                {
                    case "1":
                        Console.WriteLine("Prikaz svih letova");
                        break;
                    case "2":
                        Console.WriteLine("Dodavanje leta");
                        break;
                    case "3":
                        Console.WriteLine("Pretraživanje letova");
                        break;
                    case "4":
                        Console.WriteLine("Uređivanje leta");
                        break;
                    case "5":
                        Console.WriteLine("Brisanje leta");
                        break;
                    default:
                        if (flightsMenuChoice != "0")
                            Console.WriteLine("Neispravan unos!");
                        break;
                }
            }
            while (flightsMenuChoice != "0");
        }
        static void PlanesMenu()
        {
            var planesMenuChoice = "";
            do
            {
                Console.WriteLine("1 - Prikaz svih aviona\n2 - Dodavanje novog aviona\n3 - Pretraživanje aviona\n4 - Brisanje aviona\n0 - Povratak na prethodni izbornik");
                planesMenuChoice = Console.ReadLine().Trim();
                switch (planesMenuChoice)
                {
                    case "1":
                        Console.WriteLine("Prikaz svih aviona");
                        break;
                    case "2":
                        Console.WriteLine("Dodavanje novog aviona");
                        break;
                    case "3":
                        Console.WriteLine("Pretraživanje aviona");
                        break;
                    case "4":
                        Console.WriteLine("Brisanje aviona");
                        break;
                    default:
                        if (planesMenuChoice != "5")
                            Console.WriteLine("Neispravan unos!");
                        break;
                }
            }
            while (planesMenuChoice != "0");
        }
        static void CrewMenu()
        {
            var crewMenuChoice = "";
            do
            {
                Console.WriteLine("1 - Prikaz svih posada\n2 - Kreiranje nove posade\n3 - Dodavanje osobe\n0 - Povratak na prethodni izbornik");
                crewMenuChoice = Console.ReadLine().Trim();
                switch (crewMenuChoice)
                {
                    case "1":
                        Console.WriteLine("Prikaz svih posada");
                        break;
                    case "2":
                        Console.WriteLine("Kreiranje nove posade");
                        break;
                    case "3":
                        Console.WriteLine("Dodavanje osobe");
                        break;
                    default:
                        if (crewMenuChoice != "4")
                            Console.WriteLine("Neispravan unos!");
                        break;
                }
            }
            while (crewMenuChoice != "0");
        }
    }
}
