using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieSearcher.Models;
using MovieSearcher.Services;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;

namespace MovieSearcher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController(IMovieService service) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<movie>>> GetMovies()
            => Ok(await service.GetMoviesAsync());
    }
}
