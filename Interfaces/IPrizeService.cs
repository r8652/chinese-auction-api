using exe1.Dto;
using exe1.models;

namespace exe1.Interfaces;

public interface IPrizeService
{
    Task<IEnumerable<Prize>> GetPrize();
    Task<Prize> GetPrizeById(int id);
    // מחזיר null אם התורם לא קיים
    Task<Prize?> AddPrize(AddPrize dto);
    Task<bool> DeletePrize(int id);
    Task<Prize?> UpdatePrize(Prize prize);
    Task<Donors>? GetDonorByPrizeId(int prizeId);
    Task<List<Prize>> GetFilteredPrizes(int? maxPrice, int? categoryId);
}