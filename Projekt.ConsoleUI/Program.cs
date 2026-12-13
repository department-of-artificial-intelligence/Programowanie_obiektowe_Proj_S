using Microsoft.EntityFrameworkCore;
using Projekt.Models;
using Projekt.Models.Enums;
using Projekt.Repositories.Data;
using Projekt.Repositories.Ef;
using Projekt.Services.Lekcja;
using Projekt.Services.Platnosc;
using Projekt.Services.Uczen;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite("Data Source=projekt.db")
    .Options;

await using var db = new AppDbContext(options);
await db.Database.MigrateAsync(); // creates the database if needed

var students = new EfUczenRepository(db);
var tutors = new EfKorepetytorRepository(db);
var lessons = new EfLekcjaRepository(db);
var payments = new EfPlatnoscRepository(db);

var studentService = new UczenService();
var lessonService = new LekcjaService();
var paymentService = new PlatnoscService(payments, lessons);

while (true)
{
    Console.WriteLine("""

        1. Add subject       6. Change lesson cost
        2. Add tutor         7. Change lesson status
        3. Add student       8. Add payment
        4. Add grade         9. Show everything
        5. Add lesson       10. Delete student
                             0. Exit
        """);

    var choice = Ask("Choice");
    if (choice == "0") break;

    try
    {
        switch (choice)
        {
            case "1": await AddSubject(); break;
            case "2": await AddTutor(); break;
            case "3": await AddStudent(); break;
            case "4": await AddGrade(); break;
            case "5": await AddLesson(); break;
            case "6": await ChangeCost(); break;
            case "7": await ChangeStatus(); break;
            case "8": await AddPayment(); break;
            case "9": await ShowAll(); break;
            case "10":
                Report(await students.DeleteAsync(AskInt("Student ID")));
                break;
            default: Console.WriteLine("Unknown option."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.InnerException?.Message ?? ex.Message}");
        db.ChangeTracker.Clear(); // drop unsaved changes
    }
}

async Task AddSubject()
{
    var subject = new Przedmiot(Ask("Subject name"), AskEnum<PoziomNauczania>("Level"));
    db.Przedmioty.Add(subject);
    await db.SaveChangesAsync();
    Console.WriteLine($"Added subject with ID {subject.Id}");
}

async Task AddTutor()
{
    var subject = await db.Przedmioty.FindAsync(AskInt("Subject ID"));
    if (subject == null) { Console.WriteLine("Subject not found."); return; }

    var tutor = new Korepetytor(Ask("Name"), Ask("Surname"), Ask("Email"),
        AskDecimal("Hourly rate"), subject);
    await tutors.AddAsync(tutor);
    Console.WriteLine($"Added tutor with ID {tutor.Id}");
}

async Task AddStudent()
{
    var student = new Uczen(Ask("Name"), Ask("Surname"), Ask("Email"),
        AskEnum<PoziomNauczania>("Level"), new List<Ocena>());
    await students.AddAsync(student);
    Console.WriteLine($"Added student with ID {student.Id}");
}

async Task AddGrade()
{
    var student = await students.GetByIdAsync(AskInt("Student ID"));
    if (student == null) { Console.WriteLine("Student not found."); return; }

    var grade = new Ocena((double)AskDecimal("Grade (1-5)"), Ask("Description"));
    studentService.AddGrade(student, grade);
    await students.SaveAsync();
    Console.WriteLine("Grade added.");
}

async Task AddLesson()
{
    var tutor = await tutors.GetByIdAsync(AskInt("Tutor ID"));
    if (tutor == null) { Console.WriteLine("Tutor not found."); return; }

    var student = await students.GetByIdAsync(AskInt("Student ID"));
    if (student == null) { Console.WriteLine("Student not found."); return; }

    var minutes = AskInt("Length in minutes");
    var cost = Math.Round(tutor.HourlyRate * minutes / 60, 2);

    var lesson = new Lekcja(DateTime.Now, minutes, default, cost, tutor,
        tutor.Przedmiot, new List<Uczen> { student });
    await lessons.AddAsync(lesson);
    Console.WriteLine($"Added lesson with ID {lesson.Id}, cost {lesson.Cost}");
}

async Task ChangeCost()
{
    var lesson = await lessons.GetByIdAsync(AskInt("Lesson ID"));
    if (lesson == null) { Console.WriteLine("Lesson not found."); return; }

    var ok = lessonService.ChangeCost(lesson, AskDecimal("New cost"));
    if (ok) await lessons.SaveAsync();
    Report(ok);
}

async Task ChangeStatus()
{
    var lesson = await lessons.GetByIdAsync(AskInt("Lesson ID"));
    if (lesson == null) { Console.WriteLine("Lesson not found."); return; }

    var ok = lessonService.ChangeStatus(lesson, AskEnum<StatusLekcji>("New status"));
    if (ok) await lessons.SaveAsync();
    Report(ok);
}

async Task AddPayment()
{
    var payment = new Platnosc
    {
        LessonId = AskInt("Lesson ID"),
        Amount = AskDecimal("Amount"),
        Date = DateTime.Now,
        Type = AskEnum<TypPlatnosci>("Type"),
        Status = AskEnum<StatusPlatnosci>("Status")
    };
    Report(await paymentService.CreatePaymentAsync(payment));
}

async Task ShowAll()
{
    Console.WriteLine("\nSubjects:");
    foreach (var p in await db.Przedmioty.ToListAsync())
        Console.WriteLine($"  [{p.Id}] {p.Name} ({p.Level})");

    Console.WriteLine("Tutors:");
    foreach (var t in await tutors.GetAllAsync())
        Console.WriteLine($"  [{t.Id}] {t.Name} {t.Surname}, {t.Przedmiot.Name}, {t.HourlyRate}/h");

    Console.WriteLine("Students:");
    foreach (var s in await students.GetAllAsync())
        Console.WriteLine($"  [{s.Id}] {s.Name} {s.Surname}, {s.PoziomNauczania}, " +
            $"grades: {string.Join(", ", s.Oceny.Select(o => o.NumericGrade))}");

    Console.WriteLine("Lessons:");
    foreach (var l in await lessons.GetAllAsync())
    {
        var paid = await paymentService.GetTotalPaidAsync(l.Id);
        Console.WriteLine($"  [{l.Id}] {l.Subject.Name} with {l.Tutor.Surname}, " +
            $"{l.Status}, cost {l.Cost}, paid {paid}, " +
            $"students: {string.Join(", ", l.Students.Select(s => s.Surname))}");
    }
}

static string Ask(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine()?.Trim() ?? "";
}

static int AskInt(string label)
{
    int value;
    while (!int.TryParse(Ask(label), out value))
        Console.WriteLine("Enter a whole number.");
    return value;
}

static decimal AskDecimal(string label)
{
    decimal value;
    while (!decimal.TryParse(Ask(label), out value))
        Console.WriteLine("Enter a number.");
    return value;
}

static T AskEnum<T>(string label) where T : struct, Enum
{
    var values = Enum.GetValues<T>();
    for (var i = 0; i < values.Length; i++)
        Console.WriteLine($"  {i + 1}. {values[i]}");

    int number;
    do number = AskInt(label);
    while (number < 1 || number > values.Length);
    return values[number - 1];
}

static void Report(bool ok) => Console.WriteLine(ok ? "Done." : "Operation failed.");