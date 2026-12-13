using Services.Exceptions;
using Services.Interfaces;

namespace ForumFilmowe.Menus
{
    internal class RentalMenu
    {
        private readonly IRentalService _rentalService;

        public RentalMenu(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        public async Task ShowReadyMovies()
        {
            var ready = (await _rentalService.QueueAsync()).Where(q => q.Ready).ToList();
            foreach (var item in ready)
            {
                ConsoleHelper.Success($"Możesz już odebrać film „{item.Title}” w swojej kolejce.");
            }
        }

        public async Task JoinQueue(int movieId)
        {
            int position = await _rentalService.JoinQueueAsync(movieId);
            ConsoleHelper.Success($"Twoje miejsce w kolejce: {position}.");
        }

        public async Task Rent(int movieId)
        {
            var due = await _rentalService.RentAsync(movieId);
            ConsoleHelper.Success($"Wypożyczono. Zwróć film do {due:dd.MM.yyyy}.");
        }

        public async Task History()
        {
            ConsoleHelper.Heading("Moje wypożyczenia");
            var history = await _rentalService.HistoryAsync();
            if (history.Count == 0)
            {
                ConsoleHelper.Warn("Brak wypożyczeń.");
            }

            foreach (var r in history)
            {
                var status = r.Returned.HasValue ? $"oddano {r.Returned:dd.MM.yyyy}"
                    : r.Overdue ? $"po terminie od {r.Due.AddDays(1):dd.MM.yyyy}" : $"zwrot do {r.Due:dd.MM.yyyy}";
                ConsoleHelper.Line($"  {r.Id,3}  {r.Title}  •  od {r.Start:dd.MM.yyyy}  •  {status}",
                    r.Overdue ? ConsoleColor.Yellow : ConsoleColor.Gray);
            }

            if (!history.Any(r => r.Returned == null))
            {
                return;
            }
            int id = ConsoleHelper.Number("ID wypożyczenia do zwrotu (0 – wróć)", 0);
            if (id == 0)
            {
                return;
            }

            var item = history.SingleOrDefault(r => r.Id == id && r.Returned == null)
                ?? throw new BusinessException("Wybierz aktywne wypożyczenie.");
            if (!ConsoleHelper.Confirm($"Zwrócić „{item.Title}”?"))
            {
                return;
            }

            await _rentalService.ReturnAsync(id);
            ConsoleHelper.Success("Zapisano zwrot.");
        }

        public async Task Queue()
        {
            ConsoleHelper.Heading("Moja kolejka");
            var queue = await _rentalService.QueueAsync();
            if (queue.Count == 0)
            {
                ConsoleHelper.Warn("Nie czekasz na żaden film.");
                return;
            }

            foreach (var item in queue)
            {
                var status = item.Ready ? "do odbioru" : $"miejsce {item.Position}";
                Console.WriteLine($"  {item.MovieId,3}  {item.Title}  •  {status}");
            }

            var id = ConsoleHelper.Number("ID filmu (0 – wróć)", 0);
            if (id == 0)
            {
                return;
            }

            var selected = queue.SingleOrDefault(q => q.MovieId == id)
                ?? throw new BusinessException("Wybierz ID z listy.");
            if (selected.Ready && ConsoleHelper.Confirm("Odebrać i wypożyczyć film?"))
            {
                await Rent(id);
            }
            else if (ConsoleHelper.Confirm("Zrezygnować z miejsca?"))
            {
                await _rentalService.LeaveQueueAsync(id);
                ConsoleHelper.Success("Usunięto z kolejki.");
            }
        }
    }
}
