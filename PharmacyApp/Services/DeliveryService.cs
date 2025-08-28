using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;

namespace PharmacyApp.Services
{
    public class DeliveryService
    {
        private readonly AppDbContext _context;
        public DeliveryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Delivery>> GetAllDeliveriesAsync()
        {
            return await _context.Deliveries
                .Include(d => d.User)
                .Include(d => d.Items)
                .ThenInclude(di => di.Item)
                .ToListAsync();
        }

        public async Task<Delivery?> GetDeliveryByIdAsync(int id)
        {
            return await _context.Deliveries
                .Include(d => d.User)
                .Include(d => d.Items)
                .ThenInclude(di => di.Item)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<string> GenerateNextInvoiceNumberAsync()
        {
            var lastDelivery = await _context.Deliveries
                .OrderByDescending(d => d.Id)
                .FirstOrDefaultAsync();

            int nextNumber = lastDelivery == null ? 1 : lastDelivery.Id + 1;
            return nextNumber.ToString("D8");
        }

        public async Task<Delivery> AddDeliveryAsync(Delivery delivery)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // генерирам предварително номер на фактура
                if (string.IsNullOrWhiteSpace(delivery.InvoiceNumber))
                {
                    var lastNumber = await _context.Deliveries
                        .OrderByDescending(d => d.Id)
                        .Select(d => d.InvoiceNumber)
                        .FirstOrDefaultAsync();

                    int nextNumber = 1;

                    if (!string.IsNullOrEmpty(lastNumber) && int.TryParse(lastNumber, out int lastNum))
                    {
                        nextNumber = lastNum + 1;
                    }

                    delivery.InvoiceNumber = nextNumber.ToString("D8");
                }

                _context.ChangeTracker.Clear();

                var newDelivery = new Delivery
                {
                    InvoiceNumber = delivery.InvoiceNumber,
                    DeliveryDate = delivery.DeliveryDate,
                    IsDone = delivery.IsDone,
                    UserId = delivery.UserId
                };

                _context.Deliveries.Add(newDelivery);
                await _context.SaveChangesAsync();

                foreach (var item in delivery.Items)
                {
                    var deliveryItem = new DeliveryItem
                    {
                        DeliveryId = newDelivery.Id,
                        ItemId = item.ItemId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };

                    _context.DeliveryItems.Add(deliveryItem);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetDeliveryByIdAsync(newDelivery.Id);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task CompleteDeliveryAsync(int deliveryId)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.Items)
                .ThenInclude(di => di.Item)
                .FirstOrDefaultAsync(d => d.Id == deliveryId);

            if (delivery == null)
            {
                throw new Exception("Delivery not found.");
            }

            if (delivery.IsDone)
            {
                throw new Exception("Delivery is already completed.");
            }

            delivery.IsDone = true;
            await _context.SaveChangesAsync();

            var expense = new Expense
            {
                UserId = delivery.UserId,
                Amount = delivery.Items.Sum(i => i.Quantity * i.Price),
                Date = DateTime.Now,
                Description = $"Доставка #{delivery.Id}"
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDeliveryAsync(int deliveryId)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.Items)
                .FirstOrDefaultAsync(d => d.Id == deliveryId);

            if (delivery == null)
            {
                return;
            }

            if (delivery.IsDone)
            {
                throw new Exception("Cannot delete completed delivery.");
            }

            _context.Deliveries.Remove(delivery);
            await _context.SaveChangesAsync();
        }
    }
}
