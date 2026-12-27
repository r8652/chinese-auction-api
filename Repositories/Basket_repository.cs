using exe1.data;
using exe1.Dto;
using exe1.Interfaces;
using exe1.models;
using Microsoft.EntityFrameworkCore;

namespace exe1.Repositories
{
    public class Basket_repository : IBasketRepository
    {
        private readonly ApiContext context;

        public Basket_repository(ApiContext context)
        {
            this.context = context;
        }

        //GetPurchasesByPrize
        public async Task<IEnumerable<DtoListOrders>> GetPurchasesByPrize(int prizeId)
        {
            // רק כרטיסים שנרכשו בפועל (יש להם תאריך), בלי מה שעדיין בסל
            var tickets = await context.Tickets
                .Include(t => t.Prize)
                .Include(t => t.User)
                .Where(t => t.PrizeId == prizeId && t.date > DateTime.MinValue)
                .ToListAsync();

            return tickets.Select(t => new DtoListOrders
            {
                prize = t.Prize == null ? null : PrizeListDto.From(t.Prize),
                User = t.User == null ? null : UserResponseDto.From(t.User),
                TicketAmount = 1,
                date = t.date
            });
        }
        //TheMostPurchasedPrizes
        public async Task<IEnumerable<Prize>> TheMostPurchasedPrizes()
        {
            var result = await context.Prize.ToListAsync();
            return result;
        }
        //DeleteFromBasket
        public async Task<bool> DeleteFromBasket(int basketId, int userId)
        {
            // הבדיקה של userId מונעת מחיקה של סל של משתמש אחר
            var basketItem = await context.Basket.FirstOrDefaultAsync(b => b.Id == basketId && b.User_id == userId);
            if (basketItem == null) return false;

            var relatedTickets = await context.Tickets.Where(t => t.BasketId == basketId).ToListAsync();
            context.Tickets.RemoveRange(relatedTickets);

            context.Basket.Remove(basketItem);

            await context.SaveChangesAsync();
            return true;
        }
        public async Task<Prize> GetPrizeById(int prizeId)
        {
            return await context.Prize.FindAsync(prizeId);
        }

        public async Task AddToBasket(Basket item)
        {
            await context.Basket.AddAsync(item);
            await context.SaveChangesAsync();
        }

        public async Task SavetheChanges()
        {
            await context.SaveChangesAsync();
        }
        public async Task<List<Tickets>> GetUnpaidTicketsByUserId(int userId)
        {
            return await context.Tickets
                .Where(t => t.UserId == userId && t.date == DateTime.MinValue)
                .ToListAsync();
        }

        public async Task<Basket> GetBasketOfUser(int userId)
        {
            return await context.Basket
                .Include(b => b.YourTickets)
                    .ThenInclude(t => t.Prize)
                .FirstOrDefaultAsync(b => b.User_id == userId);
        }

    }
}
