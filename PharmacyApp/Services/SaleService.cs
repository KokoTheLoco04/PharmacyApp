using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;

namespace PharmacyApp.Services
{
    public class SaleService
    {
        private readonly AppDbContext _context;
        public SaleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Sale>> GetAllSalesAsync()
        {
            return await _context.Sales
                .Include(s => s.User)
                .Include(s => s.Items)
                .ThenInclude(si => si.Item)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<Sale?> GetSaleByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.User)
                .Include(s => s.Items)
                .ThenInclude(si => si.Item)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sale> AddSaleAsync(Sale sale)
        {
            foreach(var item in sale.Items)
            {
                var availableQuantity = await GetCurrentQuantityAsync(item.ItemId);

                if(availableQuantity < item.Quantity)
                {
                    throw new Exception($"Недостатъчно количество. Налично: {availableQuantity}, Искано: {item.Quantity}");
                }
            }

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
            return sale;
        }

        public async Task CompleteSaleAsync(int saleId)
        {
            var sale = await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == saleId);

            if(sale == null)
            {
                throw new Exception("Продажбата не е намерена.");
            }

            if (sale.IsDone)
            {
                throw new Exception("Продажбата вече е приключена");
            }

            sale.IsDone = true;
            await _context.SaveChangesAsync();

            var income = new Income
            {
                UserId = sale.UserId,
                Amount = sale.Items.Sum(i => i.Quantity * i.Price),
                Date = DateTime.Now,
                Description = $"Продажба #{sale.Id}"
            };

            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCurrentQuantityAsync(int itemId)
        {
            var delivered = await _context.DeliveryItems
                .Where(di => di.ItemId == itemId && di.Delivery.IsDone)
                .SumAsync(di => (int?)di.Quantity) ?? 0;

            var sold = await _context.SaleItems
                .Where(si => si.ItemId == itemId && si.Sale.IsDone)
                .SumAsync(si => (int?)si.Quantity) ?? 0;

            return delivered - sold;
        }

    }
}
