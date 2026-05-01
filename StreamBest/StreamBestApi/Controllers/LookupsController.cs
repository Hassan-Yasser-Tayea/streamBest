using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamBestBAL.Services;
using StreamBestApi.DTOs.Responses;
using StreamBestDAL.Entities;
using StreamBestBLL.DTOs;
using StreamBestApi.Mappers;
namespace StreamBestApi.Controllers
{
    [Route("api/V1/Language")]
    [ApiController]
    public class LookupsController : ControllerBase
    {
        private readonly LanguageService _LangsService;
        private readonly GenreService _GenreService;
        private readonly CountryService _CountryService;

        public LookupsController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _LangsService = new LanguageService(connectionString);
            _GenreService = new GenreService(connectionString);
            _CountryService = new CountryService(connectionString);
        }
        [HttpGet("Languages")]
        public async Task<ActionResult> GetLanagues()
        {
            List<LanguageDTO> Languages = await _LangsService.GetLanguages();

            if (Languages.Count > 0)
            {
                return Ok(new Response() { Message= "Langauges Get Successfully",Success=true,Data=Languages });
            }
            else if (Languages.Count == 0)
            {
                return NotFound(new Response() { Message = "Langauges Not Found" });
            }
            else
            {
                return BadRequest(new Response(){ Message = "Somthing Was Wrong"});
            }
        }

        [HttpGet("Genres")]
        public async Task<ActionResult> GetGenres()
        {
            List<GenreDTO> Genres = await _GenreService.GetGenres();

            if (Genres.Count == 0 || Genres == null)
            {
                return NotFound(new Response{ Message = "Genres Not Found"});
            }
            else if (Genres.Count > 0)
            {
                return Ok(new Response{ Message = "Genres Get Successfully", Success = true, Data = GenreMapper.ToModel(Genres) });
            }
            else
            {
                return BadRequest(new Response{ Message = "Somthing Was Wrong"});
            }
        }
        [HttpGet("Countries")]
        public async Task<ActionResult> GetCountires()
        {
            List<CountryDTO> Countries = await _CountryService.GetCountries();

            if (Countries == null)
            {
                return NotFound(new Response{ Message = "Countries Not Found"});
            }
            else if (Countries.Count > 0)
            {
                return Ok(new Response{ Message = "Countries Get Successfully", Success = true, Data = CountryMapper.ToModel(Countries) });
            }
            else
            {
                return BadRequest(new Response{ Message = "Somthing Was Wrong"});
            }
        }
    }
}
