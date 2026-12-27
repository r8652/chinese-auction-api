using exe1.data;
using exe1.Interfaces;
using exe1.models;
using Microsoft.EntityFrameworkCore;

namespace exe1.Repositories
{
    public class Doner_repository : IDonorRepository
    {
        private readonly ApiContext context;

        public Doner_repository(ApiContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Donors>> GetDonors()
        {
            return await context.Donors.Include(d => d.Prizes).ToListAsync();
        }

        public async Task<Donors> AddNewDoners(Donors donor)
        {
            await context.Donors.AddAsync(donor);
            await context.SaveChangesAsync();
            return donor;
        }

        public async Task<Donors> GetDonorsById(int id)
        {
            return await context.Donors.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task saveDonors(Donors donor)
        {
            context.Donors.Update(donor);
            await context.SaveChangesAsync();
        }
        //DeleteDonor
        public async Task<bool> DeleteDonor(int id)
        {
            var donor = await context.Donors.Include(d => d.Prizes).FirstOrDefaultAsync(d => d.Id == id);
            if (donor == null) return false;

            // מוחקים את המתנות של התורם ואת הכרטיסים שלהן, ולא נוגעים בסלים של משתמשים
            var prizeIds = donor.Prizes.Select(p => p.Id).ToList();

            var tickets = await context.Tickets.Where(t => prizeIds.Contains(t.PrizeId)).ToListAsync();
            context.Tickets.RemoveRange(tickets);

            var linkedBaskets = await context.Basket
                .Where(b => b.PrizeId != null && prizeIds.Contains(b.PrizeId.Value))
                .ToListAsync();
            foreach (var basket in linkedBaskets)
            {
                basket.PrizeId = null;
            }

            context.Prize.RemoveRange(donor.Prizes.ToList());
            context.Donors.Remove(donor);

            await context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<Prize>> GetPrizesByDonorId(int donorId)
        {
            return await context.Prize
                .Where(p => p.Doner_id == donorId)
                .ToListAsync();
        }


    }
}