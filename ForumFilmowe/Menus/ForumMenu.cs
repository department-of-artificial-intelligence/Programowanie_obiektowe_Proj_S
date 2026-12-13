using Model.Enums;
using Services.DTO.Posts;
using Services.Exceptions;
using Services.Interfaces;

namespace ForumFilmowe.Menus
{
    internal class ForumMenu
    {
        private readonly IAuthService _authService;
        private readonly IForumService _forumService;
        private readonly IRentalService _rentalService;

        public ForumMenu(IAuthService authService,
            IForumService forumService,
            IRentalService rentalService)
        {
            _authService = authService;
            _forumService = forumService;
            _rentalService = rentalService;
        }

        public async Task AddReview(int movieId)
        {
            int grade = ConsoleHelper.Number("Ocena 1–10", 1, 10);
            string content = ConsoleHelper.Ask("Recenzja");
            await _forumService.AddReviewAsync(movieId, grade, content);
            ConsoleHelper.Success("Recenzja czeka na akceptację.");
        }

        private static void PrintEntry(ForumEntry entry)
        {
            bool review = entry.Type == EntryType.Post;
            var prefix = review ? $"P{entry.Id} • {entry.Movie} • {entry.Grade}/10"
                : $"   K{entry.Id} • pod P{entry.PostId} • {entry.Movie}";
            string status = "opublikowano";
            if (entry.Status == ModerationStatus.Pending)
            {
                status = "oczekuje";
            }
            else if (entry.Status == ModerationStatus.Rejected)
            {
                status = "odrzucono";
            }

            var local = DateTime.SpecifyKind(entry.CreatedAt, DateTimeKind.Utc).ToLocalTime();
            Console.WriteLine($"  {prefix} • {entry.Author} • {local:dd.MM.yyyy HH:mm} • {status}");
            var liked = entry.Liked ? " (lubisz)" : "";
            Console.WriteLine($"  {(review ? "" : "   ")}{entry.Content}   [+{entry.Likes}]{liked}");
        }

        private static ForumEntry Pick(List<ForumEntry> entries, string label = "Kod wpisu (np. P1 lub K2)")
        {
            var key = ConsoleHelper.Ask(label).ToUpperInvariant();
            return entries.SingleOrDefault(e => key == (e.Type == EntryType.Post ? "P" : "K") + e.Id)
                ?? throw new BusinessException("Wybierz kod wpisu z listy.");
        }

        public async Task Forum(int? movieId = null)
        {
            if (_authService.CurrentUser != null)
            {
                foreach (var r in (await _rentalService.HistoryAsync()).Where(r => r.Overdue))
                {
                    ConsoleHelper.Warn($"Przypomnienie o zwrocie „{r.Title}”. Termin minął {r.Due:dd.MM.yyyy}.");
                }
            }
            while (true)
            {
                ConsoleHelper.Heading("Forum   /   P – recenzja, K – komentarz");
                var entries = await _forumService.ReadAsync(movieId);
                if (entries.Count == 0)
                {
                    ConsoleHelper.Warn("Brak opublikowanych recenzji. Recenzent może dodać wpis w szczegółach filmu.");
                    return;
                }

                var replies = entries.Where(e => e.Type == EntryType.Comment).ToLookup(e => e.PostId);
                foreach (var review in entries.Where(e => e.Type == EntryType.Post))
                {
                    Console.WriteLine();
                    PrintEntry(review);
                    foreach (var comment in replies[review.Id])
                    {
                        PrintEntry(comment);
                    }
                }

                if (_authService.CurrentUser == null)
                {
                    return;
                }

                Console.WriteLine("\n  1  Skomentuj    2  Polub lub cofnij    3  Moje wpisy    0  Wróć");
                if (_authService.CurrentUser.IsAdmin)
                {
                    Console.WriteLine("  4  Usuń wpis");
                }
                switch (ConsoleHelper.Ask("Wybór"))
                {
                    case "0":
                        return;
                    case "1":
                        var post = Pick(entries, "Kod recenzji (np. P1)");
                        if (post.Type != EntryType.Post)
                        {
                            throw new BusinessException("Wskaż recenzję.");
                        }

                        await _forumService.AddCommentAsync(post.Id, ConsoleHelper.Ask("Komentarz"));
                        ConsoleHelper.Success("Komentarz czeka na akceptację.");
                        break;
                    case "2":
                        var entry = Pick(entries);
                        bool liked = await _forumService.ToggleLikeAsync(entry.Type, entry.Id);
                        ConsoleHelper.Success(liked ? "Dodano polubienie." : "Cofnięto polubienie.");
                        break;
                    case "3":
                        await MyEntries();
                        break;
                    case "4" when _authService.CurrentUser.IsAdmin:
                        await DeleteEntry(Pick(entries));
                        break;
                    default:
                        ConsoleHelper.Warn("Nieznana opcja.");
                        break;
                }
            }
        }

        private async Task DeleteEntry(ForumEntry entry)
        {
            var what = entry.Type == EntryType.Post ? "recenzję wraz z komentarzami" : "komentarz";
            if (!ConsoleHelper.Confirm($"Usunąć {what} i powiązane polubienia?"))
            {
                return;
            }

            await _forumService.DeleteAsync(entry.Type, entry.Id);
            ConsoleHelper.Success("Usunięto wpis.");
        }

        public async Task MyEntries()
        {
            ConsoleHelper.Heading("Moje wpisy");
            var entries = await _forumService.MyEntriesAsync();
            if (entries.Count == 0)
            {
                ConsoleHelper.Warn("Jeszcze nie masz wpisów.");
                return;
            }

            foreach (var e in entries)
            {
                PrintEntry(e);
            }

            var action = ConsoleHelper.Ask("1 – edytuj | 2 – usuń | 0 – wróć");
            if (action == "0")
            {
                return;
            }

            if (action != "1" && action != "2")
            {
                throw new BusinessException("Nieznana opcja.");
            }

            var selected = Pick(entries);
            if (action == "2")
            {
                await DeleteEntry(selected);
                return;
            }
            int? grade = selected.Type == EntryType.Post
                ? ConsoleHelper.Number($"Ocena 1–10 [{selected.Grade}]", 1, 10, selected.Grade) : null;
            var text = ConsoleHelper.Ask("Nowa treść (Enter zachowuje poprzednią)");
            if (text == "")
            {
                text = selected.Content;
            }

            if (text == selected.Content && grade == selected.Grade)
            {
                return;
            }

            await _forumService.EditAsync(selected.Type, selected.Id, text, grade);
            ConsoleHelper.Success("Zapisano zmiany i przekazano wpis do ponownej moderacji.");
        }

        public async Task Moderation()
        {
            while (true)
            {
                ConsoleHelper.Heading("Moderacja   /   wpisy oczekujące");
                var pending = await _forumService.PendingAsync();
                if (pending.Count == 0)
                {
                    ConsoleHelper.Success("Brak wpisów do rozpatrzenia.");
                    return;
                }

                foreach (var item in pending)
                {
                    PrintEntry(item);
                }

                var choice = ConsoleHelper.Ask("1 – akceptuj | 2 – odrzuć | 3 – usuń | 0 – wróć");
                if (choice == "0")
                {
                    return;
                }

                if (choice != "1" && choice != "2" && choice != "3")
                {
                    continue;
                }

                var entry = Pick(pending);
                if (choice == "3")
                {
                    await DeleteEntry(entry);
                }
                else
                {
                    await _forumService.ModerateAsync(entry.Type, entry.Id, choice == "1");
                    ConsoleHelper.Success("Zapisano decyzję.");
                }
            }
        }
    }
}
