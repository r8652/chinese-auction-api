using exe1.models;

namespace exe1.Dto
{
    public class DtoListOrders
    {
       public PrizeListDto? prize { get; set; }

        public UserResponseDto? User { get; set; }
        public int TicketAmount { get; set; }
       
        public DateTime date { get; set; }
    }
}
