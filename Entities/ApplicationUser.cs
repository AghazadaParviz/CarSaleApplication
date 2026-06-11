using System.ComponentModel.DataAnnotations;

namespace CarSaleApplication.Entities
{
    public class ApplicationUser
    {
        public int UserId { get; set; }
        [MaxLength(25)]
        public string Username { get; set; }
    }
}
