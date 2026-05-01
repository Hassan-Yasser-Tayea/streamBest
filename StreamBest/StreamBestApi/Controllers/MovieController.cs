using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamBestBAL.Services;
using StreamBestApi.DTOs.Responses;
using StreamBestDAL.Entities;
using StreamBestApi.Models.Movie;
using StreamBestApi.Models;
using StreamBestApi.Models.Video;
using Microsoft.Identity.Client;
namespace StreamBestApi.Controllers
{
    [Route("api/V1/Movie")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly MovieService _movieSerivce;
        private readonly UserService _userService;
        public MovieController(IConfiguration configuration) {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _movieSerivce = new MovieService(connectionString);
            _userService = new UserService(connectionString);
        }
        [HttpPost("UploadVido")]
        public async Task<ActionResult> UploadVideo(UploadMovieRequest Request)
        {
           UserEntity user = await _userService.GetUserByToken(Request.Token);
            if (user != null || user.RoleName == "Admin")
            {
                bool IsUploaded = await _movieSerivce.Upload(Request.VideoID,Request.Duration,
                                                            Request.VideoURL_480,Request.VideoURL_720,
                                                            Request.VideoURL_1080,Request.IsTrailer);
                if (IsUploaded)
                {
                    return Ok(new Response() { Success = true, Message = "videoUploadedSuccessfully" });
                }else
                {
                    return BadRequest(new Response() { Message = "Failed To Upload Video" });
                }

            }else
            {
                return Unauthorized(new Response() { Message = "Unauthorized" });
            }
        }
        [HttpGet("{ID}")]
        public async Task<ActionResult> GetMovie(int ID)
        {
            MovieEntity Entity =await _movieSerivce.Get(ID);

            if(Entity == null)
            {
                return NotFound(new Response {Message="Movie Not Found"});
            }else
            {
                GetMovieRequest MovieModel = new GetMovieRequest()
                {
                    MovieID = Entity.MovieID,
                    GenreName = Entity.GenreName,
                    CountryName = Entity.CountryName,
                    LanguageName = Entity.LanguageName,
                    Title = Entity.Title,
                    Description = Entity.Description,
                    Duration = Entity.Duration,
                    ViewCount = Entity.ViewCount,
                    ReleaseYear = Entity.ReleaseYear,
                    Cast = Entity.Cast,
                    TrailerURL = Entity.TrailerURL,
                    PosterURL = Entity.PosterURL,
                    RatingAverage = Entity.RatingAverage,
                    VideoURL_480 = Entity.VideoURL_480,
                    VideoURL_720 = Entity.VideoURL_720,
                    VideoURL_1080 = Entity.VideoURL_1080
                };
                return Ok( new Response{Message="Movie Get Successfully",Success=true,Data= MovieModel });
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetMovies()
        {
            List<MovieEntity> Movies = await _movieSerivce.GetAll();

            if (Movies == null || Movies.Count == 0)
            {
                return NotFound(new Response{ Message = "Movies Not Found"});
            }
            else
            {
                List<GetMovieRequest> Response = new List<GetMovieRequest>();
                foreach (MovieEntity MovieEntity in Movies)
                {
                    GetMovieRequest MovieModel = new GetMovieRequest()
                    {
                        MovieID = MovieEntity.MovieID,
                        GenreName = MovieEntity.GenreName,
                        CountryName = MovieEntity.CountryName,
                        LanguageName = MovieEntity.LanguageName,
                        Title = MovieEntity.Title,
                        Description = MovieEntity.Description,
                        Duration = MovieEntity.Duration,
                        ViewCount = MovieEntity.ViewCount,
                        ReleaseYear = MovieEntity.ReleaseYear,
                        Cast = MovieEntity.Cast,
                        TrailerURL = MovieEntity.TrailerURL,
                        PosterURL = MovieEntity.PosterURL,
                        RatingAverage = MovieEntity.RatingAverage,
                        VideoURL_480 = MovieEntity.VideoURL_480,
                        VideoURL_720 = MovieEntity.VideoURL_720,
                        VideoURL_1080 = MovieEntity.VideoURL_1080
                    };
                    Response.Add(MovieModel);
                }
                return Ok(new Response { Message = "Movie Get Successfully", Success = true, Data = Response });
            }
        }
        [HttpPost]
        public async Task<ActionResult> AddMovie(AddMovieRequest Request)
        {
            UserEntity User = await _userService.GetUserByToken(Request.Token);
            if (User != null && User.RoleName == "Admin")
            {
                if (Request != null)
                {
                    MovieEntity NewMovie = new MovieEntity()
                    {
                        GenreID = Request.GenreID,
                        CountryID = Request.CountryID,
                        LanguageID = Request.LanguageID,
                        Title = Request.Title,
                        Description = Request.Description,
                        Duration = Request.Duration,
                        ReleaseYear = Request.ReleaseYear,
                        Cast = Request.Cast,
                    };
                    int NewMovieID = await _movieSerivce.Add(NewMovie);
                    if (NewMovieID > 0)
                        return Ok(new Response() { Message = "Movie Added Successfully", Success = true });
                    else
                        return BadRequest(new Response() { Message = "Failed To Add Movie" });
                }
                else
                {
                    return BadRequest(new Response() { Message = "Somthing Was Wrong" });
                }
            }
            else
            {
                return BadRequest(new Response() { Message = "Unauthorized Access" });
            }   
        }
        [HttpPut]
        public async Task<ActionResult> UpdateMovie(UpdateMovieRequest Request)
        {
            UserEntity User = await _userService.GetUserByToken(Request.Token);
            if (User != null && User.RoleName == "Admin")
            {
                if (Request != null)
                {
                    MovieEntity movieEntity = new MovieEntity()
                    {
                        MovieID = Request.MovieID,
                        Title = Request.Title,
                        Description = Request.Description,
                        Duration = Request.Duration,
                        ReleaseYear = Request.ReleaseYear,
                        GenreID = Request.GenreID,
                        CountryID = Request.CountryID,
                        LanguageID = Request.LanguageID,
                        Cast = Request.Cast
                    };

                    bool IsUpdated = await _movieSerivce.Update(movieEntity);
                    if (IsUpdated)
                        return Ok(new Response() { Message = "Movie Updated Successfully", Success = true });
                    else
                        return BadRequest(new Response() { Message = "Failed To Update Movie" });
                }
                else
                {
                    return BadRequest(new Response() { Message = "Somthing Was Wrong" });
                }
            }
            else
            {
                return BadRequest(new Response() { Message = "Unauthorized Access" });
            }
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteMovie(string Token, int MovieID)
        {
            UserEntity User = await _userService.GetUserByToken(Token);
            if (User != null && User.RoleName == "Admin")
            {
                if (MovieID > 0)
                {
                    bool IsDeleted = await _movieSerivce.DeleteMovie(MovieID);
                    if (IsDeleted)
                        return Ok(new Response() { Message = "Movie Deleted Successfully", Success = true });
                    else
                        return BadRequest(new Response() { Message = "Failed To Delete Moview or Movie Already Deleted" });
                }else
                {
                    return BadRequest(new Response() { Message = "Enter Valid MovieID" });
                }
            }
            else
            {
                return BadRequest(new Response() { Message = "Unauthorized Access" });
            }
        }
    }
}
