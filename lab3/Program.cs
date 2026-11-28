
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    // Krok 1 - Klasa abstrakcyjna Person

    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Person()
        {
            FirstName = "";
            LastName = "";
        }

        public Person(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException(
                    "Imię i nazwisko nie mogą być puste.");
            }

            FirstName = firstName;
            LastName = lastName;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }


    // Krok 2 - Klasa Author

    public class Author : Person
    {
        public string Nationality { get; set; }

        public Author() : base()
        {
            Nationality = "";
        }

        public Author(string firstName, string lastName,
            string nationality) : base(firstName, lastName)
        {
            Nationality = nationality;
        }

        public override string ToString()
        {
            return $"~ autor: {base.ToString()}/{Nationality}";
        }
    }


    // Krok 3 - Klasa Librarian

    public class Librarian : Person
    {
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }

        public Librarian() : base()
        {
            HireDate = DateTime.MinValue;
            Salary = 0;
        }

        public Librarian(string firstName, string lastName,
            DateTime hireDate, decimal salary)
            : base(firstName, lastName)
        {
            if (salary < 0)
            {
                throw new ArgumentException(
                    "Wynagrodzenie nie może być ujemne.");
            }

            HireDate = hireDate;
            Salary = salary;
        }

        public override string ToString()
        {
            return $"~ bibliotekarz: {base.ToString()}/" +
                   $"{HireDate:dd.MM.yyyy}/{Salary:F2} PLN";
        }
    }


    // Krok 4 - Interfejs IBarCodeGenerator

    public interface IBarCodeGenerator
    {
        string GenerateBarCode();
    }


    // Krok 5 - Klasa abstrakcyjna Item

    public abstract class Item : IBarCodeGenerator
    {
        public string Title { get; set; }
        public int Id { get; set; }
        public string Publisher { get; set; }
        public DateTime DateOfIssue { get; set; }

        public Item()
        {
            Title = "";
            Id = 0;
            Publisher = "";
            DateOfIssue = DateTime.MinValue;
        }

        public Item(string title, int id,
            string publisher, DateTime dateOfIssue)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "Tytuł nie może być pusty.");
            }

            if (id <= 0)
            {
                throw new ArgumentException(
                    "Id musi być większe od zera.");
            }

            Title = title;
            Id = id;
            Publisher = publisher;
            DateOfIssue = dateOfIssue;
        }

        public abstract string GenerateBarCode();

        public override string ToString()
        {
            return $"{Title}/{Id}/{Publisher}/" +
                   $"{DateOfIssue:dd.MM.yyyy}";
        }
    }


    // Krok 6 - Klasa Book

    public class Book : Item
    {
        public int PageCount { get; set; }
        public List<Author> Authors { get; set; }

        public Book() : base()
        {
            PageCount = 0;
            Authors = new List<Author>();
        }

        public Book(string title, int id, string publisher,
            DateTime dateOfIssue, int pageCount,
            List<Author> authors)
            : base(title, id, publisher, dateOfIssue)
        {
            if (pageCount <= 0)
            {
                throw new ArgumentException(
                    "Liczba stron musi być dodatnia.");
            }

            if (authors == null)
            {
                throw new ArgumentNullException(nameof(authors));
            }

            PageCount = pageCount;
            Authors = new List<Author>();

            foreach (Author author in authors)
            {
                AddAuthor(author);
            }
        }

        public void AddAuthor(Author author)
        {
            if (author == null)
            {
                throw new ArgumentNullException(nameof(author));
            }

            if (!Authors.Contains(author))
            {
                Authors.Add(author);
            }
        }

        public void RemoveAuthor(Author author)
        {
            Authors.Remove(author);
        }

        public override string GenerateBarCode()
        {
            return $"B-{Id}-{DateOfIssue:yyyyMMdd}-{Publisher}";
        }

        public override string ToString()
        {
            return $"- Książka: {base.ToString()}/{PageCount}/" +
                   $"Autorzy:\n{string.Join("\n", Authors)}";
        }
    }


    // Krok 7 - Klasa Journal

    public class Journal : Item
    {
        public int Number { get; set; }

        public Journal() : base()
        {
            Number = 0;
        }

        public Journal(string title, int id,
            string publisher, DateTime dateOfIssue, int number)
            : base(title, id, publisher, dateOfIssue)
        {
            if (number <= 0)
            {
                throw new ArgumentException(
                    "Numer czasopisma musi być dodatni.");
            }

            Number = number;
        }

        public override string GenerateBarCode()
        {
            return $"J-{Id}-{DateOfIssue:yyyyMMdd}-{Number}";
        }

        public override string ToString()
        {
            return $"- Czasopismo: {base.ToString()}/{Number}";
        }
    }


    // Krok 8 - Interfejs IItemManagement

    public interface IItemManagement
    {
        string GetAllItems(string s = "");

        Item? FindItemBy(int id);

        Item? FindItemBy(string title);

        Item? FindItem(Func<Item, bool> predicate);
    }


    // Krok 9 - Klasa Catalog

    public class Catalog : IItemManagement
    {
        public string ThematicDepartment { get; set; }
        public List<Item> Items { get; set; }

        public Catalog(List<Item> items)
            : this("", items)
        {
        }

        public Catalog(string thematicDepartment,
            List<Item> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            ThematicDepartment = thematicDepartment;
            Items = new List<Item>();

            foreach (Item item in items)
            {
                AddItem(item);
            }
        }

        // Dodawanie pozycji do katalogu

        public void AddItem(Item item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (Items.Any(i => i.Id == item.Id))
            {
                throw new InvalidOperationException(
                    "Pozycja o takim ID już istnieje.");
            }

            Items.Add(item);
        }

        // Usuwanie pozycji z katalogu

        public void RemoveItem(Item item)
        {
            Items.Remove(item);
        }

        // Wyswietlanie wszystkich pozycji

        public string GetAllItems(string s = "")
        {
            return s + "\n" + string.Join("\n", Items);
        }

        // Wyszukiwanie po identyfikatorze

        public Item? FindItemBy(int id)
        {
            return Items.FirstOrDefault(i => i.Id == id);
        }

        // Wyszukiwanie po tytule

        public Item? FindItemBy(string title)
        {
            return Items.FirstOrDefault(i => i.Title == title);
        }

        // Wyszukiwanie za pomoca Func

        public Item? FindItem(Func<Item, bool> predicate)
        {
            return Items.FirstOrDefault(predicate);
        }

        // Wyszukiwanie za pomoca petli

        public Item? FindItemWithExpression(
            Func<Item, bool> predicate)
        {
            foreach (Item item in Items)
            {
                if (predicate(item))
                {
                    return item;
                }
            }

            return null;
        }

        // Wyszukiwanie za pomoca Predicate

        public Item? FindItemWithPredicate(
            Predicate<Item> predicate)
        {
            return Items.Find(predicate);
        }

        public override string ToString()
        {
            return $"* Katalog: {ThematicDepartment}/" +
                   $"Pozycje:\n{string.Join("\n", Items)}";
        }
    }


    // Krok 10 - Klasa Library

    public class Library : IItemManagement
    {
        public string Address { get; set; }
        public List<Librarian> Librarians { get; set; }
        public List<Catalog> Catalogs { get; set; }

        public Library()
        {
            Address = "";
            Librarians = new List<Librarian>();
            Catalogs = new List<Catalog>();
        }

        public Library(string address,
            List<Librarian> librarians,
            List<Catalog> catalogs) : this()
        {
            if (librarians == null || catalogs == null)
            {
                throw new ArgumentException(
                    "Listy nie mogą być null.");
            }

            Address = address;

            foreach (Librarian librarian in librarians)
            {
                AddLibrarian(librarian);
            }

            foreach (Catalog catalog in catalogs)
            {
                AddCatalog(catalog);
            }
        }

        // Dodawanie bibliotekarza

        public void AddLibrarian(Librarian librarian)
        {
            if (librarian == null)
            {
                throw new ArgumentNullException(nameof(librarian));
            }

            if (!Librarians.Contains(librarian))
            {
                Librarians.Add(librarian);
            }
        }

        // Usuwanie bibliotekarza

        public void RemoveLibrarian(Librarian librarian)
        {
            Librarians.Remove(librarian);
        }

        // Wyswietlanie wszystkich bibliotekarzy

        public string GetAllLibrarians(string s = "")
        {
            return s + "\n" + string.Join("\n", Librarians);
        }

        // Dodawanie katalogu

        public void AddCatalog(Catalog catalog)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            if (Catalogs.Any(c =>
                c.ThematicDepartment == catalog.ThematicDepartment))
            {
                throw new InvalidOperationException(
                    "Katalog o tej nazwie już istnieje.");
            }

            foreach (Item item in catalog.Items)
            {
                if (FindItemBy(item.Id) != null)
                {
                    throw new InvalidOperationException(
                        "Pozycja o takim ID już istnieje w bibliotece.");
                }
            }

            Catalogs.Add(catalog);
        }

        // Usuwanie katalogu

        public void RemoveCatalog(Catalog catalog)
        {
            Catalogs.Remove(catalog);
        }

        // Dodawanie pozycji do wybranego katalogu

        public void AddItem(Item item, string thematicDepartment)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Catalog? catalog = Catalogs.FirstOrDefault(
                c => c.ThematicDepartment == thematicDepartment);

            if (catalog == null)
            {
                throw new InvalidOperationException(
                    "Nie znaleziono katalogu.");
            }

            if (FindItemBy(item.Id) != null)
            {
                throw new InvalidOperationException(
                    "Pozycja o takim ID już istnieje.");
            }

            catalog.AddItem(item);
        }

        // Wyswietlanie wszystkich pozycji

        public string GetAllItems(string s = "")
        {
            return s + "\n" + string.Join("\n", Catalogs);
        }

        // Wyszukiwanie po ID w calej bibliotece

        public Item? FindItemBy(int id)
        {
            return Catalogs
                .SelectMany(c => c.Items)
                .FirstOrDefault(i => i.Id == id);
        }

        // Wyszukiwanie po tytule w calej bibliotece

        public Item? FindItemBy(string title)
        {
            return Catalogs
                .SelectMany(c => c.Items)
                .FirstOrDefault(i => i.Title == title);
        }

        // Wyszukiwanie wedlug dowolnego warunku

        public Item? FindItem(Func<Item, bool> predicate)
        {
            return Catalogs
                .SelectMany(c => c.Items)
                .FirstOrDefault(predicate);
        }

        public override string ToString()
        {
            return $"■ Biblioteka: {Address}";
        }
    }


    // Krok 11 - Klasa generyczna raportu

    public class GroupedItemsByKeyReport<TKey, TValue>
    {
        public TKey Key { get; set; }
        public List<TValue> Items { get; set; }

        public GroupedItemsByKeyReport()
        {
            Key = default!;
            Items = new List<TValue>();
        }

        public GroupedItemsByKeyReport(
            TKey key, List<TValue> items)
        {
            Key = key;
            Items = items;
        }

        public override string ToString()
        {
            return $"Klucz grupy: {Key}/" +
                   $"Liczba pozycji: {Items.Count}/" +
                   $"Pozycje:\n{string.Join("\n", Items)}";
        }
    }


    // Krok 12 - Klasa statyczna do grupowania

    public static class GroupItemsHelper
    {
        public static List<GroupedItemsByKeyReport<TKey, TValue>>
            GroupItemsBy<TKey, TValue>(
                IEnumerable<TValue> items,
                Func<TValue, TKey> keySelector)
        {
            var groupedItems = items
                .GroupBy(keySelector)
                .Select(group =>
                    new GroupedItemsByKeyReport<TKey, TValue>
                    {
                        Key = group.Key,
                        Items = group.ToList()
                    })
                .ToList();

            return groupedItems;
        }
    }


    // Krok 13 - Program glowny

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy operacji podstawowych");
            Console.WriteLine("----------------------------------------");

            // Tworzenie autorow

            Author a1 = new Author(
                "Anna", "Tracz", "polska");

            Author a2 = new Author(
                "Jan", "Bielik", "polska");

            Author a3 = new Author(
                "Maria", "Miłka", "polska");

            // Tworzenie ksiazek

            Item i1 = new Book(
                "Kompendium programisty",
                2,
                "PolPress",
                new DateTime(2065, 12, 6),
                500,
                new List<Author> { a1, a2 });

            ((Book)i1).AddAuthor(a3);

            Item i4 = new Book(
                "Kompendium administratora baz danych",
                3,
                "PolPress",
                new DateTime(2065, 5, 1),
                500,
                new List<Author> { a3 });

            ((Book)i4).AddAuthor(a1);

            // Tworzenie czasopisma

            Item i2 = new Journal(
                "Przegląd techniczny",
                1,
                "MyPress",
                new DateTime(2060, 6, 1),
                1);

            // Generowanie kodow kreskowych

            string bookBarCode = i1.GenerateBarCode();

            Console.WriteLine(
                $"{i1}\nKod kreskowy: {bookBarCode}");

            string journalBarCode = i2.GenerateBarCode();

            Console.WriteLine(
                $"{i2}\nKod kreskowy: {journalBarCode}");

            // Tworzenie katalogu

            List<Item> items1 = new List<Item>
            {
                i1, i2, i4
            };

            Catalog c1 = new Catalog(
                "Książki o programowaniu", items1);

            c1.AddItem(new Journal(
                "Wzorce programistyczne",
                5,
                "ITPress",
                new DateTime(2060, 2, 14),
                1));

            Console.WriteLine(c1);

            Console.WriteLine(
                c1.GetAllItems("Wszystkie pozycje w katalogu:"));


            // Testy wyszukiwania

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy wyszukiwania przedmiotów");
            Console.WriteLine("----------------------------------------");

            string searchedValue = "Kompendium programisty";

            Item? foundedItemByTitle = c1.FindItem(
                item => item.Title == searchedValue);

            Item? foundedItemById = c1.FindItem(
                item => item.Id == 1);

            Item? foundedItemByDateRange = c1.FindItem(
                item => item.DateOfIssue >= new DateTime(2055, 1, 1)
                     && item.DateOfIssue <= new DateTime(2085, 12, 31));

            Console.WriteLine(
                "Wyszukanie po ID:\n" + foundedItemById);

            Console.WriteLine(
                "Wyszukanie po tytule:\n" + foundedItemByTitle);

            Console.WriteLine(
                "Wyszukanie po datach:\n" + foundedItemByDateRange);

            Item? foundedItemByIdOld = c1.FindItemBy(1);

            Item? foundedItemByTitleOld =
                c1.FindItemBy(searchedValue);

            Console.WriteLine(
                "Wyszukanie po ID (wersja 2):\n" +
                foundedItemByIdOld);

            Console.WriteLine(
                "Wyszukanie po tytule (wersja 2):\n" +
                foundedItemByTitleOld);


            // Testy bibliotek

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy dla bibliotek");
            Console.WriteLine("----------------------------------------");

            Person l1 = new Librarian(
                "Maja", "Kowal", DateTime.Today, 2040);

            Person l2 = new Librarian(
                "Jan", "Morus", DateTime.Today, 2040);

            Library lib1 = new Library(
                "Częstochowa, Armii Krajowej 36",
                new List<Librarian> { (Librarian)l1 },
                new List<Catalog>());

            lib1.AddLibrarian((Librarian)l2);

            Console.WriteLine(
                lib1.GetAllLibrarians("Wszyscy bibliotekarze:"));

            Catalog c2 = new Catalog(
                "Powieści", new List<Item>());

            lib1.AddCatalog(c2);
            lib1.AddCatalog(c1);

            Item i3 = new Book(
                "Głos większości",
                4,
                "Nasze wersy",
                new DateTime(2061, 3, 8),
                800,
                new List<Author> { a1 });

            lib1.AddItem(i3, "Powieści");

            Console.WriteLine(lib1);

            Console.WriteLine(
                lib1.GetAllItems("Wszystkie pozycje w bibliotece:"));

            Item? foundedById = lib1.FindItemBy(4);

            Item? foundedByTitle =
                lib1.FindItemBy(searchedValue);

            Item? foundedByLambda =
                lib1.FindItem(x => x.Publisher == "ITPress");

            Console.WriteLine(foundedById);
            Console.WriteLine(foundedByTitle);
            Console.WriteLine(foundedByLambda);


            // Testy dodawania i usuwania

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy dodawania i usuwania przedmiotów");
            Console.WriteLine("----------------------------------------");

            Catalog c3 = new Catalog(
                "Literatura fantastyczna", new List<Item>());

            Library lib2 = new Library(
                "Warszawa, Marszałkowska 12",
                new List<Librarian>(),
                new List<Catalog> { c3 });

            Book bookToAdd = new Book(
                "Lot ku centrum",
                5,
                "Super Press",
                new DateTime(2060, 6, 1),
                350,
                new List<Author> { a1 });

            c3.AddItem(bookToAdd);

            Console.WriteLine("Po dodaniu książki:");

            Console.WriteLine(
                c3.GetAllItems("Pozycje w katalogu:"));

            c3.RemoveItem(bookToAdd);

            Console.WriteLine("Po usunięciu książki:");

            Console.WriteLine(
                c3.GetAllItems("Pozycje w katalogu:"));


            // Testy zlozonych warunkow wyszukiwania

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy złożonych warunków wyszukiwania");
            Console.WriteLine("----------------------------------------");

            Item? foundByMultipleConditions =
                lib1.FindItem(
                    x => x.Publisher == "ITPress" &&
                    x.DateOfIssue >= new DateTime(2040, 1, 1));

            Console.WriteLine(
                "Wyszukiwanie po wielu warunkach:");

            Console.WriteLine(foundByMultipleConditions);

            Console.WriteLine(
                "Pozycja zawierająca w tytule 'ę':");

            Console.WriteLine(
                lib1.Catalogs[0].FindItem(
                    c => c.Title.Contains('ę')));

            Console.WriteLine(
                "Wyszukiwanie za pomocą Predicate:");

            Console.WriteLine(
                lib1.Catalogs[0].FindItemWithPredicate(
                    c => c.Title.Contains('ę')));

            Console.WriteLine(
                "Wyszukiwanie za pomocą pętli:");

            Console.WriteLine(
                lib1.Catalogs[0].FindItemWithExpression(
                    c => c.Title.Contains('ę')));


            // Testy blednych argumentow

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy dla błędnych argumentów");
            Console.WriteLine("----------------------------------------");

            Item? nonExistentItem = lib1.FindItemBy(999);

            Console.WriteLine(
                "Wyszukiwanie nieistniejącego przedmiotu (ID 999):");

            Console.WriteLine(
                nonExistentItem?.ToString() ??
                "Nie znaleziono przedmiotu");

            try
            {
                lib1.AddItem(bookToAdd, "Nieistniejący katalog");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Błąd: " + ex.Message);
            }

            try
            {
                c1.AddItem(i1);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Błąd: " + ex.Message);
            }


            // Grupowanie po roku wydania

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy grupowania po roku wydania");
            Console.WriteLine("----------------------------------------");

            List<GroupedItemsByKeyReport<int, Item>> groupedByYear =
                GroupItemsHelper.GroupItemsBy(
                    lib1.Catalogs
                        .SelectMany(c => c.Items)
                        .ToList(),
                    item => item.DateOfIssue.Year);

            foreach (var group in groupedByYear)
            {
                Console.WriteLine(group);
            }


            // Grupowanie po wydawcy

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy grupowania po wydawcy");
            Console.WriteLine("----------------------------------------");

            List<GroupedItemsByKeyReport<string, Item>>
                groupedByPublisher =
                GroupItemsHelper.GroupItemsBy(
                    lib1.Catalogs
                        .SelectMany(c => c.Items)
                        .ToList(),
                    item => item.Publisher);

            foreach (var group in groupedByPublisher)
            {
                Console.WriteLine(group);
            }


            // Grupowanie ksiazek po liczbie stron

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy grupowania książek po liczbie stron");
            Console.WriteLine("----------------------------------------");

            List<GroupedItemsByKeyReport<int, Book>>
                groupedByPageCount =
                GroupItemsHelper.GroupItemsBy(
                    lib1.Catalogs
                        .SelectMany(c => c.Items)
                        .OfType<Book>()
                        .ToList(),
                    item => item.PageCount);

            foreach (var group in groupedByPageCount)
            {
                Console.WriteLine(group);
            }


            // Grupowanie autorow po narodowosci

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testy grupowania autorów po narodowości");
            Console.WriteLine("----------------------------------------");

            List<GroupedItemsByKeyReport<string, Author>>
                groupedByNationality =
                GroupItemsHelper.GroupItemsBy(
                    lib1.Catalogs
                        .SelectMany(c => c.Items)
                        .OfType<Book>()
                        .SelectMany(b => b.Authors)
                        .Distinct()
                        .ToList(),
                    author => author.Nationality);

            foreach (var group in groupedByNationality)
            {
                Console.WriteLine(group);
            }


            // Dodatkowe testy usuwania

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Dodatkowe testy usuwania");
            Console.WriteLine("----------------------------------------");

            ((Book)i1).RemoveAuthor(a3);

            Console.WriteLine("Książka po usunięciu autora:");
            Console.WriteLine(i1);

            lib1.RemoveLibrarian((Librarian)l2);

            Console.WriteLine(
                lib1.GetAllLibrarians("Pozostali bibliotekarze:"));

            lib1.RemoveCatalog(c2);

            Console.WriteLine(
                lib1.GetAllItems("Po usunięciu katalogu:"));

            Console.WriteLine("\nKoniec programu.");
            Console.ReadKey();
        }
    }
}
