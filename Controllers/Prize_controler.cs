using exe1.Dto;
using exe1.Interfaces;
using exe1.models;
using exe1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exe1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrizeController : ControllerBase
    {
        private readonly IPrizeService prize_Service;

        public PrizeController(IPrizeService prizeService)
        {
            prize_Service = prizeService;
        }

        [HttpGet("GetListPrize")]
        public async Task<ActionResult> GetPrize()
        {
            var prize = await prize_Service.GetPrize();
            return Ok(prize.Select(PrizeListDto.From));
        }

        [HttpGet("GetPriceById")]
        public async Task<ActionResult<PrizeListDto>> GetPrizeById(int id)
        {
            var prize = await prize_Service.GetPrizeById(id);
            if (prize == null) return NotFound("המתנה לא נמצאה");
            return Ok(PrizeListDto.From(prize));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost("AddPrize")]
        public async Task<ActionResult<PrizeListDto>> AddPrize(exe1.Dto.AddPrize dto)
        {
            var addPrize = new AddPrize
            {
                Name = dto.Name,
                Descraption = dto.Descraption,
                Doner_id = dto.Doner_id,
                category_id = dto.category_id,
                price = dto.price,
                ImageUrl=dto.ImageUrl
            };
            var prize = await prize_Service.AddPrize(addPrize);
            if (prize == null) return BadRequest("התורם לא נמצא");
            return Ok(PrizeListDto.From(prize));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("DeletePrize/{id}")]
        public async Task<bool> DeletePrize(int id)
        {
            return await prize_Service.DeletePrize(id);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("UpdatePrize/{id}")]
        public async Task<IActionResult> UpdatePrize(int id, PrizeDto dto)
        {
            var p = await prize_Service.UpdatePrize(new Prize
            {
                Id = id,
                Name = dto.Name,
                Descraption = dto.Descraption,
                ImageUrl = dto.ImageUrl,
                price = dto.price 
            });

            if (p == null) return NotFound("הפרס לא נמצא");

            var resultDto = new PrizeDto
            {
                Id = p.Id,
                Name = p.Name,
                Descraption = p.Descraption,
                ImageUrl = p.ImageUrl,
                price = p.price
            };

            return Ok(resultDto);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("GetDonorByPrizeId/{prizeId}")]
        public async Task<ActionResult<Donors>> GetDonorByPrizeId(int prizeId)
        {
            var donor = await prize_Service.GetDonorByPrizeId(prizeId);

            if (donor == null)
            {
                return NotFound($"לא נמצא תורם עבור מתנה עם מזהה {prizeId}");
            }

            return Ok(donor);
        }
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<PrizeListDto>>> GetByFilters(int? price, int? category)
        {
            var result = await prize_Service.GetFilteredPrizes(price, category);
            return Ok(result.Select(PrizeListDto.From));
        }
    }
}