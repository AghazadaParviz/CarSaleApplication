namespace CarSaleApplication.Entities
{
    public class Image
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public int CarAnnouncementId { get; set; }
        public CarAnnouncement CarAnnouncement { get; set; }
    }
}
