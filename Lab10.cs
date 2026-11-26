namespace Lab10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 19.11.2026
            // dzisiaj listy i kolekcje -> nie będzie tego na kolokwium

            // Zadanie 10.1
            Console.WriteLine("Lista autorów: ");

            List<string> autorzy = new List<string> { "Mickiewicz", "Słowacki", "Szymborska", "J.K. Rowling" };

            Console.WriteLine(string.Join(", ", autorzy));
            Console.WriteLine("Pojemność listy: {0}", autorzy.Capacity);

            Console.WriteLine("Z jakiej funkcji chcesz skorzystać?");
            Console.WriteLine("1. Sprawdzenie czy nazwisko znajduje się na liście");
            Console.WriteLine("2. Dodanie dwóch nazwisk do listy");
            Console.WriteLine("3. Usunięcie nazwiska z listy");
            Console.WriteLine("4. Wyczyszczenie listy");
            Console.WriteLine("Wybierz numer funkcji: ");
            Console.WriteLine("---------------------------------------------------");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine("Jakie nazwisko chcesz sprawdzić?");
                    string nazwisko = Console.ReadLine();

                    if (autorzy.Contains(nazwisko))
                    {
                        Console.WriteLine("Znajduje się na liście na pozycji {0}!",
                            autorzy.IndexOf(nazwisko));
                    }
                    else
                    {
                        Console.WriteLine("Nie znajduje się na liście!");
                    }
                    break;

                case "2":
                    int ilosc = 2;

                    while (ilosc > 0)
                    {
                        Console.WriteLine("Jakie nazwisko chcesz dodać do listy?");
                        string nazwisko_autora = Console.ReadLine();

                        if (autorzy.Contains(nazwisko_autora))
                        {
                            Console.WriteLine("Nazwisko znajduje się już na liście!");
                        }
                        else
                        {
                            Console.WriteLine("Na jakiej pozycji chcesz dodać nazwisko?");
                            int pozycja = 0;

                            while (!int.TryParse(Console.ReadLine(), out pozycja)
                                || pozycja < 0 || pozycja > autorzy.Count)
                            {
                                Console.WriteLine(
                                    "Nieprawidłowa pozycja! Wprowadź pozycję (0 - {0}):",
                                    autorzy.Count);
                            }

                            autorzy.Insert(pozycja, nazwisko_autora);
                            Console.WriteLine("Dodano nazwisko do listy!");
                            ilosc--;
                        }
                    }
                    break;

                case "3":
                    Console.WriteLine("Jakie nazwisko chcesz usunąć z listy?");
                    string nazwisko_do_usuniecia = Console.ReadLine();

                    if (autorzy.Contains(nazwisko_do_usuniecia))
                    {
                        autorzy.Remove(nazwisko_do_usuniecia);
                        Console.WriteLine("Usunięto nazwisko z listy!");
                    }
                    else
                    {
                        Console.WriteLine("Nie znajduje się na liście!");
                    }
                    break;

                case "4":
                    autorzy.Clear();
                    Console.WriteLine("Wyczyszczono listę!");
                    Console.WriteLine("Liczba elementów: {0}", autorzy.Count);
                    break;

                default:
                    Console.WriteLine("Nieprawidłowy wybór!");
                    break;
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Lista autorów po wykonaniu operacji:");

            if (autorzy.Count == 0)
            {
                Console.WriteLine("Lista jest pusta!");
            }
            else
            {
                Console.WriteLine(string.Join(", ", autorzy));
            }


            // Zadanie 10.2
            Dictionary<string, string> nazwa_ksiazki = new Dictionary<string, string>();

            nazwa_ksiazki.Add("1_Hr", "Harry Potter");
            nazwa_ksiazki.Add("2_Wn", "Wiedźmin");
            nazwa_ksiazki.Add("3_Pz", "Pan Tadeusz");
            nazwa_ksiazki.Add("4_La", "Lalka");

            Console.WriteLine("Zawartość słownika:");

            foreach (var item in nazwa_ksiazki)
            {
                Console.WriteLine("{0}: {1}", item.Key, item.Value);
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Z jakiej funkcji chcesz skorzystać?");
            Console.WriteLine("1. Dodawanie książki, jeżeli klucza nie ma w słowniku");
            Console.WriteLine("2. Dodawanie książki, jeżeli tytułu nie ma w słowniku");
            Console.WriteLine("3. Usuwanie książki ze słownika");

            string funkcja = Console.ReadLine();

            switch (funkcja)
            {
                case "1":
                    Console.WriteLine("Podaj klucz książki: ");
                    string klucz = Console.ReadLine();

                    Console.WriteLine("Podaj tytuł książki: ");
                    string tytul = Console.ReadLine();

                    if (nazwa_ksiazki.ContainsKey(klucz))
                    {
                        Console.WriteLine("Książka o podanym kluczu już istnieje!");
                    }
                    else
                    {
                        nazwa_ksiazki.Add(klucz, tytul);
                        Console.WriteLine("Dodano książkę do słownika!");
                    }
                    break;

                case "2":
                    Console.WriteLine("Podaj klucz książki: ");
                    klucz = Console.ReadLine();

                    Console.WriteLine("Podaj tytuł książki: ");
                    tytul = Console.ReadLine();

                    if (nazwa_ksiazki.ContainsValue(tytul))
                    {
                        Console.WriteLine("Książka o podanym tytule już istnieje!");
                    }
                    else if (nazwa_ksiazki.ContainsKey(klucz))
                    {
                        Console.WriteLine("Książka o podanym kluczu już istnieje!");
                    }
                    else
                    {
                        nazwa_ksiazki.Add(klucz, tytul);
                        Console.WriteLine("Dodano książkę do słownika!");
                    }
                    break;

                case "3":
                    Console.WriteLine("Podaj klucz książki do usunięcia: ");
                    klucz = Console.ReadLine();

                    if (nazwa_ksiazki.ContainsKey(klucz))
                    {
                        nazwa_ksiazki.Remove(klucz);
                        Console.WriteLine("Usunięto książkę ze słownika!");
                    }
                    else
                    {
                        Console.WriteLine("Książka nie znajduje się w słowniku!");
                    }
                    break;

                default:
                    Console.WriteLine("Nieprawidłowy wybór funkcji!");
                    break;
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Zawartość słownika po wykonaniu operacji:");

            foreach (var item in nazwa_ksiazki)
            {
                Console.WriteLine("{0}: {1}", item.Key, item.Value);
            }


            // Zadanie 10.3
            SortedList<int, string> zwierzeta = new SortedList<int, string>();

            zwierzeta.Add(1, "Pies");
            zwierzeta.Add(2, "Kot");
            zwierzeta.Add(3, "Królik");
            zwierzeta.Add(4, "Papuga");

            Console.WriteLine("Lista zwierząt: ");

            foreach (var item in zwierzeta)
            {
                Console.WriteLine("{0}: {1}", item.Key, item.Value);
            }

            int function = 0;

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Z jakiej funkcji chcesz skorzystać?");
            Console.WriteLine("1. Dodawanie zwierzęcia do listy");
            Console.WriteLine("2. Zmiana nazwy zwierzęcia dla podanego klucza");
            Console.WriteLine("3. Usuwanie zwierzęcia z listy");

            function = Convert.ToInt32(Console.ReadLine());

            switch (function)
            {
                case 1:
                    Console.WriteLine("Podaj klucz zwierzęcia: ");
                    int klucz = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Podaj nazwę zwierzęcia: ");
                    string nazwa = Console.ReadLine();

                    try
                    {
                        zwierzeta.Add(klucz, nazwa);
                        Console.WriteLine("Dodano zwierzę do listy!");
                    }
                    catch (ArgumentException)
                    {
                        Console.WriteLine("Zwierzę o podanym kluczu już istnieje!");
                    }
                    break;

                case 2:
                    Console.WriteLine("Podaj klucz zwierzęcia, którego nazwę chcesz zmienić: ");
                    klucz = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Podaj nową nazwę zwierzęcia: ");
                    nazwa = Console.ReadLine();

                    try
                    {
                        string stara_nazwa = zwierzeta[klucz];
                        zwierzeta[klucz] = nazwa;

                        Console.WriteLine("Zmieniono nazwę z {0} na {1}!",
                            stara_nazwa, nazwa);
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("Nie ma zwierzęcia o podanym kluczu!");
                    }
                    break;

                case 3:
                    Console.WriteLine("Podaj klucz zwierzęcia, które chcesz usunąć: ");
                    klucz = Convert.ToInt32(Console.ReadLine());

                    if (zwierzeta.ContainsKey(klucz))
                    {
                        zwierzeta.Remove(klucz);
                        Console.WriteLine("Usunięto zwierzę z listy!");
                    }
                    else
                    {
                        Console.WriteLine("Nie ma zwierzęcia o podanym kluczu!");
                    }
                    break;

                default:
                    Console.WriteLine("Nieprawidłowy wybór funkcji!");
                    break;
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Lista zwierząt po wykonaniu operacji:");

            foreach (var item in zwierzeta)
            {
                Console.WriteLine("{0}: {1}", item.Key, item.Value);
            }


            // Zadanie 10.4
            SortedDictionary<Int64, string> pracownicy = new SortedDictionary<Int64, string>();

            pracownicy.Add(12345678910, "Jan Kowalski");
            pracownicy.Add(98765432101, "Anna Nowak");
            pracownicy.Add(45678901234, "Piotr Wiśniewski");
            pracownicy.Add(56789012345, "Katarzyna Zielińska");

            Console.WriteLine("Lista pracowników: ");

            foreach (var item in pracownicy)
            {
                Console.WriteLine("{0}: {1}", item.Key, item.Value);
            }

            int funkcyjka = 0;

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Z jakiej funkcji chcesz skorzystać?");
            Console.WriteLine("1. Dodawanie pracownika");
            Console.WriteLine("2. Zmiana danych pracownika dla podanego numeru PESEL");
            Console.WriteLine("3. Usuwanie nazwiska z listy");

            funkcyjka = Convert.ToInt32(Console.ReadLine());

            switch (funkcyjka)
            {
                case 1:
                    Console.WriteLine("Podaj numer PESEL pracownika: ");
                    Int64 pesel = Convert.ToInt64(Console.ReadLine());

                    Console.WriteLine("Podaj imię i nazwisko pracownika: ");
                    string nazwisko = Console.ReadLine();

                    try
                    {
                        pracownicy.Add(pesel, nazwisko);
                        Console.WriteLine("Dodano pracownika do listy!");
                    }
                    catch (ArgumentException)
                    {
                        Console.WriteLine("Pracownik o podanym numerze PESEL już istnieje!");
                    }
                    break;

                case 2:
                    Console.WriteLine("Podaj numer PESEL pracownika, którego dane chcesz zmienić: ");
                    Int64 nr_pesel = Convert.ToInt64(Console.ReadLine());

                    Console.WriteLine("Podaj nowe imię i nazwisko pracownika: ");
                    nazwisko = Console.ReadLine();

                    try
                    {
                        string stare_nazwisko = pracownicy[nr_pesel];
                        pracownicy[nr_pesel] = nazwisko;

                        Console.WriteLine("Zmieniono dane pracownika z {0} na {1}!",
                            stare_nazwisko, nazwisko);
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("Nie ma pracownika o podanym numerze PESEL!");
                    }
                    break;

                case 3:
                    Console.WriteLine("Podaj imię i nazwisko pracownika do usunięcia: ");
                    nazwisko = Console.ReadLine();

                    if (pracownicy.ContainsValue(nazwisko))
                    {
                        Int64 klucz_do_usuniecia = 0;

                        foreach (var item in pracownicy)
                        {
                            if (item.Value == nazwisko)
                            {
                                klucz_do_usuniecia = item.Key;
                                break;
                            }
                        }

                        pracownicy.Remove(klucz_do_usuniecia);
                        Console.WriteLine("Usunięto pracownika z listy!");
                    }
                    else
                    {
                        Console.WriteLine("Nie ma pracownika o podanym nazwisku!");
                    }
                    break;

                default:
                    Console.WriteLine("Nieprawidłowy wybór funkcji!");
                    break;
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Lista pracowników po wykonaniu operacji:");

            foreach (var item in pracownicy)
            {
                Console.WriteLine("{0}: {1}", item.Key, item.Value);
            }
        }
    }
}
