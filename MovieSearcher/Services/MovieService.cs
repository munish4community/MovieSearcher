using MovieSearcher.Models;

namespace MovieSearcher.Services
{

    public class MovieService : IMovieService
    {
        static List<movie> movies = new List<movie>
           {
                new movie { mov_id = 1, mov_title = "Inception", mov_year = "2010", mov_time = "148", mov_lang = "English", mov_dt_rel = "2010-07-16", mov_rel_country = "USA" },
                new movie { mov_id = 2, mov_title = "The Dark Knight", mov_year = "2008", mov_time = "152 min", mov_lang = "English", mov_dt_rel = "2008-07-18", mov_rel_country = "USA" },
                new movie { mov_id = 3, mov_title = "Interstellar", mov_year = "2014", mov_time = "169 min", mov_lang = "English", mov_dt_rel = "2014-11-07", mov_rel_country = "USA" },
           };
        public async Task<List<movie>> GetMoviesAsync()
           => await Task.FromResult(movies);
    }
}
