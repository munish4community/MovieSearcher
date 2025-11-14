namespace MovieSearcher.Services
{
    public interface IMovieService
    {
        Task<List<Models.movie>> GetMoviesAsync();
    }
}
