using System.ComponentModel.DataAnnotations;

namespace CarSaleApplication.Entities
{
    public class Model
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public int BrandId { get; set; }
        public Brand Brand { get; set; }
    }
}
