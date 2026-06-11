using System.ComponentModel.DataAnnotations;

namespace CarSaleApplication.Entities
{
    public class Brand
    {
        public int Id { get; set; }
        [MaxLength(30)]
        public string Name { get; set; }
        public List<Model> Models { get; set; }
    }
}
