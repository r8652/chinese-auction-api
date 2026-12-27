using System.Security.Claims;
using exe1.Dto;
using exe1.Interfaces;
using exe1.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exe1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService basket_Service;

        public BasketController(IBasketService basketService)
        {
            basket_Service = basketService;
        }

        // המזהה נלקח מהטוקן אחרי שהשרת אימת את החתימה שלו
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [Authorize(Roles = Roles.Admin)]
        [HttpGet("GetPurchasesByPrize/{prizeId}")]
        public async Task<ActionResult<IEnumerable<DtoListOrders>>> GetPurchasesByPrize(int prizeId)
        {
            return Ok(await basket_Service.GetPurchasesByPrize(prizeId));
        }

        [AllowAnonymous]
        [HttpGet("TheMostPurchasedPrizes")]
        public async Task<ActionResult<PrizeListDto>> TheMostPurchasedPrizes()
        {
            return Ok(PrizeListDto.From(await basket_Service.TheMostPurchasedPrizes()));
        }

        [AllowAnonymous]
        [HttpGet("TheMostExpensivePrize")]
        public async Task<ActionResult<PrizeListDto>> theMostExpensivePrize()
        {
            return Ok(PrizeListDto.From(await basket_Service.theMostExpensivePrize()));
        }

        // מסיר מהסל את כל הכרטיסים של מתנה אחת
        [HttpDelete("DeleteItem/{prizeId}")]
        public async Task<IActionResult> DeleteItem(int prizeId)
        {
            var result = await basket_Service.RemoveItemFromBasket(prizeId, CurrentUserId);

            if (!result)
            {
                return NotFound(new { message = "הפריט לא נמצא בסל" });
            }

            return Ok(new { message = "הפריט הוסר בהצלחה מהסל" });
        }

        [HttpPost("AddToBasket/{prizeId}")]
        public async Task<IActionResult> AddToBasket(int prizeId)
        {
            try
            {
                await basket_Service.AddItemToBasketAsync(CurrentUserId, prizeId);
                return Ok(new { message = "הצלחה!", userId = CurrentUserId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetMyBasket")]
        public async Task<IActionResult> GetMyBasket()
        {
            return Ok(await basket_Service.GetBasketByUserIdAsync(CurrentUserId));
        }

        [HttpPost("CompleteOrder")]
        public async Task<IActionResult> CompleteOrder()
        {
            var result = await basket_Service.CompleteOrder(CurrentUserId);
            return Ok(new { message = result });
        }
    }
}
