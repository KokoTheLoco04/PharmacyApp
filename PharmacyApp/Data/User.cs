namespace PharmacyApp.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int PharmacyId { get; set; }
        public Pharmacy Pharmacy { get; set; } = null!;

        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public ICollection<Income> Incomes { get; set; } = new List<Income>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}