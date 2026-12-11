using CinemaNetworkManagement.Model;

namespace CinemaNetworkManagement.Dal;

public class InMemorySource : ICinemasSource, ISourceEmployee, IMoviesSource
{
    private readonly List<Cinema> _cinemas = new List<Cinema>();
    private readonly List<Employee> _employees = new List<Employee>();
    private readonly List<Movie> _movies = new List<Movie>();

    public List<Cinema> AllCinemas() => new List<Cinema>(_cinemas);
    public List<Employee> AllEmployees() => new List<Employee>(_employees);
    public List<Movie> AllMovies() => new List<Movie>(_movies);

    public bool AddCinema(Cinema cinema)
    {
        if (_cinemas.Exists(item => item.Id == cinema.Id))
            return false;

        _cinemas.Add(cinema);
        return true;
    }

    public bool AddEmployee(Employee employee)
    {
        if (_employees.Exists(item => item.Id == employee.Id))
            return false;

        _employees.Add(employee);
        return true;
    }

    public bool AddMovie(Movie movie)
    {
        if (_movies.Exists(item => item.Id == movie.Id))
            return false;

        _movies.Add(movie);
        return true;
    }

    // Kopie list zawieraja te same obiekty, wiec zmiany sa juz widoczne w zrodle.
    public bool UpdateCinema(Cinema cinema) => _cinemas.Contains(cinema);
    public bool UpdateEmployee(Employee employee) => _employees.Contains(employee);
    public bool UpdateMovie(Movie movie) => _movies.Contains(movie);
}
