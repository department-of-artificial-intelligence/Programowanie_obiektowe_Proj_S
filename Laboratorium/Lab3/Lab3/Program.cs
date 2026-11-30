using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab3
{
    abstract class Person {

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Person() {
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public Person(string firstName, string lastName) {
            FirstName = firstName;
            LastName = lastName;
        }
        public override string ToString()
        {
            return FirstName + " " + LastName;
        }
    }
    class Author : Person {
        public string Nationality { get; set; } = string.Empty;
        public Author() : base() {
            Nationality = string.Empty;
        }
        public Author(string firstName, string lastName, string nationality) : base(firstName, lastName)
        {
            Nationality = nationality;
        }

        public override string ToString()
        {
            return "~ autor: " + FirstName + " " + LastName + "/" + Nationality;
        }
    }

    class Librarian : Person {
        public DateTime HireDate { get; set; } = DateTime.MinValue;
        public decimal Salary { get; set; } = 0;
        public Librarian() : base()
        {
            HireDate = DateTime.MinValue;
            Salary = 0;
        }
        public Librarian(string firstName, string lastName, DateTime hireDate, decimal salary) : base(firstName, lastName) {
            HireDate = hireDate;
            Salary = salary;
        }
        public override string ToString()
        {
            return "~bibliotekarz: " + FirstName + " " + LastName + "/" + HireDate + "/" + Salary;
        }
    }
    public interface IBarCodeGenerator{
        public string GenerateBarCode();
    }

    abstract class Item : IBarCodeGenerator
    {
        public string Title { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Publisher { get; set; }
        public DateTime DateOfIssue { get; set; } = DateTime.MinValue;

        public Item() : this("", 0, "", DateTime.MinValue){}
        public Item(string title, int id, string publisher,
            DateTime dateOfIssue)
        {
            Title = title;
            Id = id;
            Publisher = publisher;
            DateOfIssue = dateOfIssue;
        }
        public override string ToString() {
            return Title + "/" + Id + "/" + Publisher + "/" + DateOfIssue;
        }

        public abstract string GenerateBarCode();
    }

    class Journal : Item {
        public int Number { get; set; }
        Journal() : base() { }

        Journal(string title, int id, string publisher,
            DateTime dateOfIssue, int number) : 
            base(title, id, publisher, dateOfIssue)
        {
            Number=number;
        }
        public override string ToString() {
            return Title + "/" + Publisher + "/" + DateOfIssue + "/" + Number;
        }

        public override string GenerateBarCode()
        {
            return $"J-{Id}-{DateOfIssue}-{Number}";
        }
    }
    class Book : Item {
        public int PageCount { get; set; } = 0;
        public List<Author> Authors = new List<Author>();
        public Book() : base() {
            PageCount = 0;
        }

        public Book(string title, int id, string publisher,
            DateTime dateOfIssue, int pageCount, List<Author> authors)
        {
            Title = title;
            Id = id;
            Publisher = publisher;
            DateOfIssue = dateOfIssue;
            PageCount = pageCount;
            Authors = authors;
        }
        public bool AddAuthor(Author author) {
            if(author != null) {Authors.Add(author); return true;}
            return false;
        }
        public bool RemoveAuthor(Author author)
        {
            if (author != null) { return Authors.Remove(author); }
            return false;
        }
        public override string ToString()
        {
            string bookString = $"{Title}/{Id}/{Publisher}/{DateOfIssue}/{PageCount}";
            foreach (Author author in Authors) {
                bookString += "/n---";
                bookString += author.ToString();
            }
            return bookString;
        }

        public override string GenerateBarCode() {
            return $"B-{Id}-{DateOfIssue}-{Publisher}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}


//do klasy BOOK zrobione