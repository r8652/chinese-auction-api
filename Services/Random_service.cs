using System.Security.Cryptography;
using exe1.Dto;
using exe1.Interfaces;
using exe1.models;

namespace exe1.Services
{
    public class Random_service : IRandomService
    {
        private readonly IRandomRepository repository;

        public Random_service(IRandomRepository repository)
        {
            this.repository = repository;
        }

        public async Task<UserResponseDto?> TheRandomPrize(int prizeId)
        {
            var prize = await repository.findprizeById(prizeId);
            if (prize == null)
            {
                throw new KeyNotFoundException("המתנה לא נמצאה");
            }

            // מתנה שכבר יש לה זוכה לא מוגרלת שוב
            if (prize.Thewinner != null || !prize.IsActive)
            {
                throw new InvalidOperationException("המתנה כבר הוגרלה");
            }

            // רק כרטיסים שנרכשו משתתפים. כל כרטיס הוא סיכוי אחד
            var ticketsList = await repository.TheRandomPrize(prizeId);
            if (ticketsList.Count == 0)
            {
                return null;
            }

            var winnerTicket = ticketsList[RandomNumberGenerator.GetInt32(ticketsList.Count)];
            var winnerUser = winnerTicket.User!;

            prize.Thewinner = winnerUser;
            prize.IsActive = false;
            await repository.SavetheChanges();

            return UserResponseDto.From(winnerUser);
        }

        public async Task<IEnumerable<DtoWinnersReport>> GetWinnerReport()
        {
            var prizes = await repository.GetWinnerReport();
            return prizes
                .Where(p => p.Thewinner != null)
                .Select(p => new DtoWinnersReport
                {
                    prize = PrizeListDto.From(p),
                    user = UserResponseDto.From(p.Thewinner!)
                })
                .ToList();
        }
    }
}
