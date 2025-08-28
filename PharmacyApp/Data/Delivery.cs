namespace PharmacyApp.Data
{
    public class Delivery
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public DateTime DeliveryDate { get; set; }
        public bool IsDone { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<DeliveryItem> Items { get; set; } = new List<DeliveryItem>();
    }
}