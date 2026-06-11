using System.ComponentModel.DataAnnotations;

namespace CarSaleApplication.Entities
{
    public class CarAnnouncement
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public string Description { get; set; }

        public Brand Brand { get; set; }

        public Model Model { get; set; }
        public List<Image> Image { get; set; } //Max 10 image gondere biler validasiyasi elave et
        public int Year { get; set; }

        [Range(100,1000000)]
        public decimal Price { get; set; }

        public bool IsApproved { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public string UserId { get; set; }

        public ApplicationUser User { get; set; }
    }
}
