using exe1.Dto;
using exe1.Interfaces;
using exe1.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exe1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class RandomControler : ControllerBase
    {
        private readonly IRandomService random_Service;

        public RandomControler(IRandomService randomService)
        {
            random_Service = randomService;
        }

        [HttpGet("TheRandomPrize")]
        public async Task<ActionResult<UserResponseDto>> TheRandomPrize(int prizeId)
        {
            try
            {
                var winner = await random_Service.TheRandomPrize(prizeId);
                if (winner == null)
                {
                    return NoContent(); // לא נרכשו כרטיסים, ולכן אין זוכה
                }
                return Ok(winner);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpGet("GetWinnerReport")]
        public async Task<IEnumerable<DtoWinnersReport>> GetWinnerReport()
        {
            return await random_Service.GetWinnerReport();
        }
    }
}
