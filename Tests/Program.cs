using DAL;
using ForumFilmowe.Menus;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
using Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Model.Enums;
using Services;
using Services.DTO.Movies;
using Services.DTO.Posts;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

var password = Guid.NewGuid().ToString("N");
int count = 0;
void Check(bool ok, string name)
{
    if (!ok) throw new Exception($"Błąd testu: {name}");
    Console.WriteLine($"OK {++count}. {name}");
}

async Task Denied(Func<Task> action, string test)
{
    try { await action(); }
    catch (BusinessException) { Check(true, test); return; }
    throw new Exception("Powinno zostać zablokowane: " + test);
}

await using (var sql = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer("Server=.;Database=Test;Trusted_Connection=True").Options))
{
    var generated = sql.Movies.AsSplitQuery().ToMovieDtos(sql, 1).ToQueryString();
    Check(generated.Contains("AVG") && generated.Contains("RentalQueue"), "Tłumaczenie katalogu na SQL Server");
    Check(!sql.Database.HasPendingModelChanges(), "Zgodność modelu i migracji");
}

await using var conn = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
await conn.OpenAsync();
var registration = new ServiceCollection();
registration.AddDbContextFactory<AppDbContext>(o => o.UseSqlite(conn));
registration.AddFilmServices();
registration.AddScoped<IUserInterface, ConsoleMenu>();
await using var provider = registration.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
await using var scope = provider.CreateAsyncScope();
var services = scope.ServiceProvider;
var factory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
var auth = services.GetRequiredService<IAuthService>();
var catalog = services.GetRequiredService<IMovieService>();
var forum = services.GetRequiredService<IForumService>();
var loans = services.GetRequiredService<IRentalService>();

await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.EnsureCreatedAsync();
    new DataSeeder().Seed(db);
    db.ChangeTracker.Clear();
    new DataSeeder().Seed(db);
    var hasher = services.GetRequiredService<IPasswordHasher<User>>();
    foreach (var account in await db.Users.ToListAsync())
        account.PasswordHash = hasher.HashPassword(account, password);
    await db.SaveChangesAsync();
    Check(await db.Actors.CountAsync() == 10 && await db.Movies.CountAsync() == 10
        && await db.Users.CountAsync() == 5 && await db.Rentals.CountAsync() == 5, "Ponowne zasilenie bazy");
}

var movies = await catalog.GetMoviesAsync();
int Movie(string title) => movies.Single(m => m.Title == title).Id;
var inter = Movie("Interstellar");
var inception = Movie("Inception");
var john = Movie("John Wick");
var matrix = Movie("The Matrix");
var details = await catalog.GetMovieByIdAsync(inter);
Check(details is { ReviewerGrade: 8.5, Actors.Count: 2, Categories.Count: 2, RentalCount: 2 }, "Obsada, kategorie, średnia i historia");
Check(await catalog.IsMovieAvailableAsync(inter) && !await catalog.IsMovieAvailableAsync(inception)
    && !await catalog.IsMovieAvailableAsync(-1) && await catalog.GetMovieByIdAsync(-1) == null, "Dostępność konkretnego filmu");
Check((await catalog.SearchMoviesAsync("reeves", Category.Action, true)).Single().Id == matrix, "Filtr po aktorze i dostępności");
Check((await catalog.GetMovieByIdAsync(inception))!.ReviewerGrade == 8
    && (await catalog.GetMovieByIdAsync(Movie("Barbie")))!.ReviewerGrade == null, "Oceny oczekujące i odrzucone poza średnią");
await Denied(() => loans.RentAsync(matrix), "Gość nie wypożycza");
await Denied(() => auth.LoginAsync("demo_jan", "niepoprawne"), "Błędne hasło");
await auth.RegisterAsync("Nowy", "Jacek", "nowy@example.test", "Film-test34!");
Check(auth.CurrentUser is { IsReviewer: false, IsAdmin: false }, "Rejestracja użytkownika standardowego");
await Denied(() => auth.RegisterAsync("Nowy", "Ewa", "inna@example.test", "Film-test34!"), "Zajęty login");
auth.Logout();
await auth.LoginAsync("Nowy", "Film-test34!");
await Denied(() => catalog.SetActiveAsync(inter, false), "Brak uprawnień administratora");
await Denied(() => forum.AddReviewAsync(inter, 5, "Test"), "Brak roli recenzenta");
await Denied(() => forum.PendingAsync(), "Brak dostępu do moderacji");
await auth.LoginAsync("demo_jan", password);
var late = (await loans.HistoryAsync()).Single(r => r.Overdue);
Check(late.MovieId == john, "Przeterminowany film");
await Denied(() => loans.JoinQueueAsync(john), "Kolejka do własnego filmu");
await auth.LoginAsync("demo_ola", password);
await Denied(() => loans.ReturnAsync(late.Id), "Zwrot cudzej pozycji");
Check(await loans.JoinQueueAsync(john) == 1, "Pierwsza osoba");
await Denied(() => loans.JoinQueueAsync(john), "Powtórne dołączenie");
await auth.LoginAsync("demo_iza", password);
Check(await loans.JoinQueueAsync(john) == 2, "Druga osoba");
await auth.LoginAsync("demo_jan", password);
await loans.ReturnAsync(late.Id);
await Denied(() => loans.ReturnAsync(late.Id), "Powtórny zwrot");
await auth.LoginAsync("demo_iza", password);
await Denied(() => loans.RentAsync(john), "Zakaz ominięcia kolejki");
await auth.LoginAsync("demo_ola", password);
Check((await loans.QueueAsync()).Single().Ready && await catalog.IsMovieAvailableAsync(john), "Pierwszeństwo po zwrocie");
await loans.LeaveQueueAsync(john);
await auth.LoginAsync("demo_iza", password);
var due = await loans.RentAsync(john);
Check(due == DateTime.Today.AddDays(21) && !(await loans.QueueAsync()).Any(), "Odbiór i termin 21 dni");
await Denied(() => loans.RentAsync(john), "Ponowne wypożyczenie");
await auth.LoginAsync("demo_admin", password);
await Denied(() => catalog.SetActiveAsync(john, false), "Blokada wycofania w trakcie wypożyczenia");
var id = await catalog.AddMovieAsync(new CreateMovieDto
{
    Title = "Próba",
    Director = "Ada",
    Producer = "Studio",
    Categories = [Category.Drama],
    YearOfRelease = 2020,
    Actors = [new MovieActorDto { FirstName = "Jan", LastName = "Nowak" }]
});
await catalog.UpdateMovieAsync(new UpdateMovieDto
{
    Id = id,
    Title = "Próba 2",
    Director = "Ada",
    Producer = "Studio",
    YearOfRelease = 2020,
    Categories = [Category.Drama, Category.Horror],
    Actors = (await catalog.GetMovieByIdAsync(id))!.Actors
});
Check(await catalog.GetMovieByIdAsync(id) is { Title: "Próba 2", Actors.Count: 1, Categories.Count: 2 }, "Dodanie i edycja filmu");
await catalog.SetActiveAsync(id, false);
Check(await catalog.GetMovieByIdAsync(id) == null && (await catalog.GetAdminCatalogAsync()).Count == 11, "Wycofanie filmu");
await catalog.SetActiveAsync(id, true);
await auth.LoginAsync("demo_karol", password);
await Denied(() => forum.AddReviewAsync(id, 11, "Recenzja"), "Zakres ocen");
await forum.AddReviewAsync(id, 10, "Świetny film");
var review = (await forum.MyEntriesAsync()).Single(e => e.Movie == "Próba 2");
Check(!(await forum.ReadAsync(id)).Any(), "Ukryta nowa recenzja");
await auth.LoginAsync("demo_ola", password);
await Denied(() => forum.EditAsync(EntryType.Post, review.Id, "edycja", 1), "Edycja cudzego wpisu");
await auth.LoginAsync("demo_admin", password);
await forum.ModerateAsync(EntryType.Post, review.Id, true);
Check((await catalog.GetMovieByIdAsync(id))!.ReviewerGrade == 10, "Publikacja oceny");
await auth.LoginAsync("demo_ola", password);
Check(await forum.ToggleLikeAsync(EntryType.Post, review.Id)
    && !await forum.ToggleLikeAsync(EntryType.Post, review.Id), "Dodawanie i cofanie polubienia");
await forum.AddCommentAsync(review.Id, "Moim zdaniem też.");
var comment = (await forum.MyEntriesAsync()).Single(e => e.PostId == review.Id);
await auth.LoginAsync("demo_admin", password);
await forum.ModerateAsync(EntryType.Comment, comment.Id, false);
Check((await forum.ReadAsync(id)).Count == 1, "Odrzucenie komentarza");
await auth.LoginAsync("demo_ola", password);
await forum.EditAsync(EntryType.Comment, comment.Id, "Podobała mi się muzyka.", null);
await auth.LoginAsync("demo_admin", password);
await forum.ModerateAsync(EntryType.Comment, comment.Id, true);
await forum.ToggleLikeAsync(EntryType.Comment, comment.Id);
await forum.ToggleLikeAsync(EntryType.Post, review.Id);
Check((await forum.ReadAsync(id)).Count == 2, "Publikacja po edycji");
await auth.LoginAsync("demo_karol", password);
await forum.EditAsync(EntryType.Post, review.Id, "Recenzja po zmianie", 8);
Check(!(await forum.ReadAsync(id)).Any(), "Edycja ponownie ukrywa wątek");
await forum.DeleteAsync(EntryType.Post, review.Id);
await using (var db = await factory.CreateDbContextAsync())
{
    Check(!await db.Posts.AnyAsync(p => p.Id == review.Id)
        && !await db.Comments.AnyAsync(c => c.PostId == review.Id)
        && !await db.CommentLikes.AnyAsync(l => l.CommentId == comment.Id)
        && !await db.PostLikes.AnyAsync(l => l.PostId == review.Id), "Usunięcie wątku z polubieniami");
}
auth.Logout();
if (Console.IsInputRedirected)
{
    var original = Console.Out;
    var input = Console.In;
    var result = new StringWriter();
    Console.SetIn(new StringReader($"3\ndemo_admin\n{password}\n7\n0\n8\n0\n6\n1\n{inter}\n0\n0\n0\n"));
    Console.SetOut(result);
    try { await services.GetRequiredService<IUserInterface>().RunAsync(); }
    finally { Console.SetOut(original); Console.SetIn(input); }
    Check(result.ToString().Contains("Administracja") && result.ToString().Contains("Moderacja")
        && result.ToString().Contains("Amelia Brand") && auth.CurrentUser == null, "Sterowanie menu");
}
