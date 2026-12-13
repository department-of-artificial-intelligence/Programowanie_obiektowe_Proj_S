using Model.Enums;
using Services.DTO.Movies;

namespace Services.Interfaces
{
    public interface IMovieService
    {
        Task<List<MovieDto>> GetMoviesAsync();
        Task<MovieDto?> GetMovieByIdAsync(int id);
        Task<bool> IsMovieAvailableAsync(int id);
        Task<List<MovieDto>> SearchMoviesAsync(string query, Category? category, bool availableOnly);
        Task<List<MovieDto>> GetAdminCatalogAsync();
        Task<int> AddMovieAsync(CreateMovieDto movie);
        Task UpdateMovieAsync(UpdateMovieDto movie);
        Task SetActiveAsync(int id, bool active);
    }
}
