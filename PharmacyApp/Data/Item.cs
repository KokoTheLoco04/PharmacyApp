using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyApp.Data
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public decimal VAT { get; set; }

        public ICollection<DeliveryItem> DeliveryItems { get; set; } = new List<DeliveryItem>();
        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();

    }
}
