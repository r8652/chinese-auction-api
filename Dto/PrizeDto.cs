using exe1.models;
using System.ComponentModel.DataAnnotations;

namespace exe1.Dto
{
    public class PrizeDto
    {
        [Required]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Descraption { get; set; }

        public string ImageUrl { get; set; }

        public int price { get; set; }

    }


    public class AddPrize
    {

        [Required]
        public string Name { get; set; }
        public string Descraption { get; set; }

        public int Doner_id { get; set; }

        public int category_id { get; set; }
        public int price { get; set; }

        public string ImageUrl { get; set; }

    }

    // זוכה כפי שמוצג לציבור: בלי טלפון ובלי דוא"ל
    public class WinnerDto
    {
        public int Id { get; set; }
        public string? name { get; set; }
    }

    // מתנה כפי שמוצגת לציבור
    public class PrizeListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Descraption { get; set; } = string.Empty;
        public int Doner_id { get; set; }
        public int price { get; set; }
        public int category_id { get; set; }
        public string? ImageUrl { get; set; }
        public int PurchacesAmount { get; set; }
        public WinnerDto? Thewinner { get; set; }
        public bool IsActive { get; set; }

        public static PrizeListDto From(Prize p) => new PrizeListDto
        {
            Id = p.Id,
            Name = p.Name,
            Descraption = p.Descraption,
            Doner_id = p.Doner_id,
            price = p.price,
            category_id = p.category_id,
            ImageUrl = p.ImageUrl,
            PurchacesAmount = p.PurchacesAmount,
            Thewinner = p.Thewinner == null ? null : new WinnerDto { Id = p.Thewinner.Id, name = p.Thewinner.name },
            IsActive = p.IsActive
        };
    }
}
