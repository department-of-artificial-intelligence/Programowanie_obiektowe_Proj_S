using System.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Model;
using Model.Enums;

namespace DAL
{
    public class DataSeeder
    {
        private const int RentalDays = Rental.LoanDays;

        public void Seed(AppDbContext context)
        {
            using var transaction = context.Database
                .BeginTransaction(IsolationLevel.Serializable);

            var actors = SeedActors(context);
            var movies = SeedMovies(context, actors);

            context.SaveChanges();

            if (!context.Users.Any())
            {
                var users = SeedUsers(context);

                SeedRentals(context, movies, users);
                SeedForum(context, movies, users);

                context.SaveChanges();
            }

            transaction.Commit();
        }

        private static Dictionary<string, Actor> SeedActors(
            AppDbContext context)
        {
            var existing = context.Actors.AsTracking().ToList();
            var actors = new Dictionary<string, Actor>();

            void AddActor(
                string firstName,
                string lastName,
                DateOnly birthDate,
                string nationality)
            {
                var actor = existing.SingleOrDefault(a =>
                    string.Equals(
                        a.FirstName.Trim(),
                        firstName,
                        StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(
                        a.LastName.Trim(),
                        lastName,
                        StringComparison.OrdinalIgnoreCase) &&
                    (a.BirthDate == birthDate || a.BirthDate == null));

                if (actor == null)
                {
                    actor = new Actor
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        BirthDate = birthDate,
                        Nationality = nationality
                    };

                    context.Actors.Add(actor);
                }

                actors.Add(lastName, actor);
            }

            AddActor("Leonardo", "DiCaprio",
                new DateOnly(1974, 11, 11), "American");

            AddActor("Matthew", "McConaughey",
                new DateOnly(1969, 11, 4), "American");

            AddActor("Anne", "Hathaway",
                new DateOnly(1982, 11, 12), "American");

            AddActor("Keanu", "Reeves",
                new DateOnly(1964, 9, 2), "Canadian");

            AddActor("Tom", "Hanks",
                new DateOnly(1956, 7, 9), "American");

            AddActor("Christian", "Bale",
                new DateOnly(1974, 1, 30), "British");

            AddActor("Morgan", "Freeman",
                new DateOnly(1937, 6, 1), "American");

            AddActor("Cillian", "Murphy",
                new DateOnly(1976, 5, 25), "Irish");

            AddActor("Ryan", "Gosling",
                new DateOnly(1980, 11, 12), "Canadian");

            AddActor("Margot", "Robbie",
                new DateOnly(1990, 7, 2), "Australian");

            return actors;
        }

        private static Dictionary<string, Movie> SeedMovies(
            AppDbContext context,
            Dictionary<string, Actor> actors)
        {
            var existing = context.Movies.AsTracking().ToList();
            var movies = new Dictionary<string, Movie>();

            void AddMovie(
                string title,
                int year,
                string director,
                string producer,
                int awards,
                string trailerId,
                Category[] categories,
                params (string LastName, string Role)[] cast)
            {
                var movie = existing.SingleOrDefault(m =>
                    m.YearOfRelease == year &&
                    string.Equals(
                        m.Title.Trim(),
                        title,
                        StringComparison.OrdinalIgnoreCase));

                if (movie == null)
                {
                    movie = new Movie
                    {
                        Title = title,
                        YearOfRelease = year,
                        Director = director,
                        Producer = producer,
                        AwardCount = awards,
                        TrailerUrl = "https://www.youtube.com/watch?v=" + trailerId,
                        IsActiveInCatalog = true
                    };

                    foreach (var category in categories)
                    {
                        movie.Categories.Add(new MovieCategory
                        {
                            Movie = movie,
                            Category = category
                        });
                    }

                    foreach (var (lastName, role) in cast)
                    {
                        movie.Actors.Add(new MovieActor
                        {
                            Movie = movie,
                            Actor = actors[lastName],
                            CharacterName = role
                        });
                    }

                    context.Movies.Add(movie);
                }

                movies.Add(title, movie);
            }

            AddMovie(
                "Interstellar",
                2014,
                "Christopher Nolan",
                "Emma Thomas",
                1,
                "zSWdZVtXT7E",
                new Category[] { Category.SciFi, Category.Drama },
                ("Hathaway", "Amelia Brand"),
                ("McConaughey", "Cooper"));

            AddMovie(
                "Inception",
                2010,
                "Christopher Nolan",
                "Emma Thomas",
                4,
                "YoHD9XEInc0",
                new Category[] { Category.SciFi, Category.Action },
                ("DiCaprio", "Dom Cobb"),
                ("Murphy", "Robert Fischer"));

            AddMovie(
                "The Dark Knight Rises",
                2012,
                "Christopher Nolan",
                "Emma Thomas",
                0,
                "GokKUqLcvD8",
                new Category[] { Category.Action, Category.Drama },
                ("Bale", "Bruce Wayne"),
                ("Hathaway", "Selina Kyle"),
                ("Freeman", "Lucius Fox"));

            AddMovie(
                "The Matrix",
                1999,
                "Lana i Lilly Wachowski",
                "Joel Silver",
                4,
                "vKQi3bBA1y8",
                new Category[] { Category.SciFi, Category.Action },
                ("Reeves", "Neo"));

            AddMovie(
                "Catch Me If You Can",
                2002,
                "Steven Spielberg",
                "Walter F. Parkes",
                0,
                "71rDQ7z4eFg",
                new Category[] { Category.Drama, Category.Comedy },
                ("DiCaprio", "Frank Abagnale Jr."),
                ("Hanks", "Carl Hanratty"));

            AddMovie(
                "Barbie",
                2023,
                "Greta Gerwig",
                "Margot Robbie",
                1,
                "pBk4NYhWNMM",
                new Category[] { Category.Comedy },
                ("Robbie", "Barbie"),
                ("Gosling", "Ken"));

            AddMovie(
                "Oppenheimer",
                2023,
                "Christopher Nolan",
                "Emma Thomas",
                7,
                "uYPbbksJxIg",
                new Category[] { Category.Drama },
                ("Murphy", "J. Robert Oppenheimer"));

            AddMovie(
                "Forrest Gump",
                1994,
                "Robert Zemeckis",
                "Wendy Finerman",
                6,
                "bLvqoHBptjg",
                new Category[] { Category.Drama, Category.Comedy },
                ("Hanks", "Forrest Gump"));

            AddMovie(
                "John Wick",
                2014,
                "Chad Stahelski",
                "Basil Iwanyk",
                0,
                "C0BMx-qxsP4",
                new Category[] { Category.Action },
                ("Reeves", "John Wick"));

            AddMovie(
                "The Wolf of Wall Street",
                2013,
                "Martin Scorsese",
                "Leonardo DiCaprio",
                0,
                "iszwuX1AK6A",
                new Category[] { Category.Drama, Category.Comedy },
                ("DiCaprio", "Jordan Belfort"),
                ("Robbie", "Naomi Lapaglia"),
                ("McConaughey", "Mark Hanna"));

            return movies;
        }

        private static Dictionary<string, User> SeedUsers(
            AppDbContext context)
        {
            var users = new Dictionary<string, User>();

            void AddUser(
                string login,
                string firstName,
                string hash,
                params UserRole[] roles)
            {
                var user = new User
                {
                    Username = login,
                    FirstName = firstName,
                    Email = login + "@example.test",
                    PasswordHash = hash
                };

                context.Users.Add(user);
                users.Add(login, user);

                foreach (var role in roles)
                {
                    context.UserRoles.Add(new UserRoleAssignment
                    {
                        User = user,
                        Role = role
                    });
                }
            }

            AddUser(
                "demo_ola",
                "Ola",
                "AQAAAAIAAYagAAAAEL11UAL1bNkTuCHWnrhXOw+XJyywnEyrH/lmMHbKmIO2vDDupDRHI4jt59tqUDEz5w==",
                UserRole.Standard);

            AddUser(
                "demo_jan",
                "Jan",
                "AQAAAAIAAYagAAAAEM0obbJYIMGEVTwt6Y6SnA3x2a3tP/rXtX21TFzS9BxMd69zKXh0tzGxMiheqc22wA==",
                UserRole.Standard);

            AddUser(
                "demo_iza",
                "Iza",
                "AQAAAAIAAYagAAAAEKQBfuziGbisqmhQ98cG9cNGWt/N+zEF+tq8/8OVEbGu5YXvofYW0PWXVnKt+0nJig==",
                UserRole.Standard,
                UserRole.Reviewer);

            AddUser(
                "demo_karol",
                "Karol",
                "AQAAAAIAAYagAAAAEIAv6WPlVMJ1vsjiwUclNjwTE4vz0AFytiidKtMlaaX8CHz5xhywW0G9VXpAhGdy0Q==",
                UserRole.Standard,
                UserRole.Reviewer);

            AddUser(
                "demo_admin",
                "Aleksandra",
                "AQAAAAIAAYagAAAAELtXBFjyP6U+IKEjk2e6N6mxwr3gjq1E0Cv6QIaHzNBbO7bsiyIz/e7LzyMtYd/jIA==",
                UserRole.Standard,
                UserRole.Administrator);

            return users;
        }

        private static void SeedRentals(
            AppDbContext context,
            Dictionary<string, Movie> movies,
            Dictionary<string, User> users)
        {
            var today = DateTime.Today;

            void AddRental(
                string title,
                string login,
                int daysAgo,
                int? returnedDaysAgo = null)
            {
                var start = today.AddDays(-daysAgo);

                context.Rentals.Add(new Rental
                {
                    Movie = movies[title],
                    User = users[login],
                    RentalDate = start,
                    DueDate = start.AddDays(RentalDays),
                    ReturnedAt = returnedDaysAgo.HasValue
                        ? today.AddDays(-returnedDaysAgo.Value)
                        : null
                });
            }

            AddRental("Interstellar", "demo_iza", 76, 64);
            AddRental("Interstellar", "demo_karol", 57, 32);
            AddRental("The Matrix", "demo_jan", 42, 33);

            AddRental("Inception", "demo_ola", 5);

            AddRental("John Wick", "demo_jan", RentalDays + 4);
        }

        private static void SeedForum(
            AppDbContext context,
            Dictionary<string, Movie> movies,
            Dictionary<string, User> users)
        {
            var now = DateTime.UtcNow;

            var ola = users["demo_ola"];
            var jan = users["demo_jan"];
            var iza = users["demo_iza"];
            var karol = users["demo_karol"];

            Post AddReview(
                string title,
                User author,
                int grade,
                int daysAgo,
                string content,
                ModerationStatus status = ModerationStatus.Accepted)
            {
                var post = new Post
                {
                    Movie = movies[title],
                    Author = author,
                    Content = content,
                    Grade = grade,
                    CreatedAt = now.AddDays(-daysAgo),
                    ModerationStatus = status
                };

                context.Posts.Add(post);

                return post;
            }

            Comment AddComment(
                Post post,
                User author,
                int daysAgo,
                string content,
                ModerationStatus status = ModerationStatus.Accepted)
            {
                var comment = new Comment
                {
                    Post = post,
                    Author = author,
                    Content = content,
                    CreatedAt = now.AddDays(-daysAgo),
                    ModerationStatus = status
                };

                context.Comments.Add(comment);

                return comment;
            }

            var space = AddReview(
                "Interstellar",
                iza,
                9,
                28,
                "Na planecie Millera każde tyknięcie zegara przypomina, " +
                "ile kosztuje ich ta wyprawa. Świetna scena.");

            var family = AddReview(
                "Interstellar",
                karol,
                8,
                24,
                "Najmocniej zapamiętałem wiadomości od dzieci. " +
                "Wolałbym tylko trochę mniej wyjaśnień w finale.");

            var matrix = AddReview(
                "The Matrix",
                karol,
                9,
                14,
                "Po latach wciąż robi wrażenie, jak szybko zmienia się " +
                "nasza perspektywa razem z perspektywą Neo.");

            AddReview(
                "Inception",
                iza,
                8,
                10,
                "Montaż pozwala śledzić kilka równoległych wydarzeń " +
                "bez gubienia się w kolejnych snach.");

            AddReview(
                "Inception",
                karol,
                6,
                2,
                "Pomysł ze znikającą grawitacją jest świetny, " +
                "ale wątek zespołu mógłby być dłuższy.",
                ModerationStatus.Pending);

            AddReview(
                "Barbie",
                iza,
                4,
                1,
                "Powtarzam swój wcześniejszy wpis.",
                ModerationStatus.Rejected);

            var clock = AddComment(
                space,
                ola,
                23,
                "Dopiero przy drugim seansie zwróciłam uwagę na ten dźwięk.");

            AddComment(
                space,
                jan,
                19,
                "Czy ktoś oglądał tę scenę w IMAX-ie?");

            var ending = AddComment(
                family,
                ola,
                12,
                "Dla mnie właśnie finał domknął historię Murph.");

            AddComment(
                matrix,
                jan,
                3,
                "Którą część serii polecacie obejrzeć później?",
                ModerationStatus.Pending);

            AddComment(
                matrix,
                ola,
                2,
                "Reklama niezwiązana z filmem.",
                ModerationStatus.Rejected);

            context.PostLikes.AddRange(
                new PostLike
                {
                    Post = space,
                    User = ola
                },
                new PostLike
                {
                    Post = space,
                    User = jan
                },
                new PostLike
                {
                    Post = family,
                    User = iza
                },
                new PostLike
                {
                    Post = matrix,
                    User = jan
                });

            context.CommentLikes.AddRange(
                new CommentLike
                {
                    Comment = clock,
                    User = jan
                },
                new CommentLike
                {
                    Comment = clock,
                    User = iza
                },
                new CommentLike
                {
                    Comment = ending,
                    User = karol
                });
        }
    }
}
