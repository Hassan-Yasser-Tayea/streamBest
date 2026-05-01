using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamBestBAL.Services;
using StreamBestApi.DTOs.Responses;
using StreamBestDAL.Entities;
namespace StreamBestApi.Controllers
{
    [Route("api/V1/Plan")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly PlanService _planService;
        public PlanController(IConfiguration configuration) {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _planService = new PlanService(connectionString);
        }
        [HttpGet]
        public async Task<ActionResult> GetPlans()
        {
            List<PlanEntity> Plans = await _planService.GetPlans();

            if(Plans.Count == 0)
            {
                return NotFound(new Response() { Message="No Plans Found"});
            }else if (Plans.Count > 0)
            {
                return Ok(new Response() { Message = "Plans Found Successfully", Success = true, Data = Plans });
            }else
            {
                return BadRequest(new Response() { Message="Somthing Was Wonrg"});
            }
        }
    }
}
