using exe1.models;

namespace exe1.Dto
{
    public class DtoRandom
    {
    }
    public class DtoWinnersReport
    {
        public PrizeListDto prize { get; set; }

        public UserResponseDto user { get; set; }
    }
}
