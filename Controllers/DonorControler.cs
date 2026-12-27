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
    // פרטי תורמים כוללים טלפון ודוא"ל, ולכן כל הבקר למנהל בלבד
    [Authorize(Roles = Roles.Admin)]
    public class DonorControler : ControllerBase

        {   
        private readonly IDonorService Donor_service;

        public DonorControler(IDonorService donorService)
        {
            Donor_service = donorService;

        }
        [HttpGet("GetDonors")]
        public async Task<IActionResult> GetDonors()
        {
            var donors = await Donor_service.GetDonors();
            return Ok(donors);
        }
        [HttpPost("AddNewDoners")]
        public async Task<Donors> AddNewDoners(DtoAddDoners dto)
        {
            return await Donor_service.AddNewDoners(dto);
        }
        [HttpPut("UpdateDonors/{id}")]
        public async Task<ActionResult<Donors>> UpdateDonors(int id, UpdateDonors dto)
        {
            var donor = await Donor_service.UpdateDonors(dto, id);
            if (donor == null) return NotFound("התורם לא נמצא במערכת");
            return Ok(donor);
        }
        [HttpDelete("DeleteDonor/{id}")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            var success = await Donor_service.DeleteDonor(id);
            if (!success)
            {
                return NotFound("התורם לא נמצא במערכת");
            }
            return Ok("התורם נמחק בהצלחה");
        }
        [HttpGet("GetDonorPrizesById/{id}")]
        public async Task<ActionResult<IEnumerable<Prize>>> GetDonorPrizes(int id)
        {
            var prizes = await Donor_service.GetPrizesByDonorId(id);

            
            if (prizes == null || !prizes.Any())
            {
                return Ok(new List<Prize>());
            }

            return Ok(prizes);
        }

    }
}