namespace PharmacyApp.Data
{
    public class Sale
    {
        public int Id { get; set; }
        public DateTime SaleDate { get; set; }
        public bool IsDone { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    }
}