using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;

namespace PharmacyApp.Services
{
    public class ItemService
    {
        private readonly AppDbContext _context;

        public ItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Item>> GetAllItemsAsync()
        {
            return await _context.Items
            .Include(i => i.DeliveryItems)
            .Include(i => i.SaleItems)
            .OrderBy(i => i.Name)
            .ToListAsync();
        }

        public async Task<Item?> GetItemByIdAsync(int id)
        {
            return await _context.Items.FindAsync(id);
        }

        public async Task AddItemAsync(Item item)
        {
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateItemAsync(Item item)
        {
            var existingItem = await _context.Items.FindAsync(item.Id);

            if (existingItem == null)
            {
                throw new KeyNotFoundException($"Item with Id {item.Id} not found.");
            }
            
            existingItem.Name = item.Name;
            existingItem.Price = item.Price;
            existingItem.VAT = item.VAT;

            _context.Items.Update(existingItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await _context.Items.FindAsync(id);

            if (item == null)
            {
                throw new KeyNotFoundException($"Item with Id {id} not found.");
            }

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
        }

        //za deliveries
        public async Task<Item?> FindByNameAsync(string name)
        {
            return await _context.Items
                .FirstOrDefaultAsync(i => i.Name.ToLower() == name.ToLower());
        }

        public async Task<int> GetAvailableQuantityAsync(int itemId)
        {
            var item = await _context.Items
                .Include(i => i.DeliveryItems)
                .Include(i => i.SaleItems)
                .FirstOrDefaultAsync(i => i.Id == itemId);

            if (item == null)
            {
                throw new KeyNotFoundException($"Item with Id {itemId} not found.");
            }

            int delivered = item.DeliveryItems.Sum(di => di.Quantity);
            int sold = item.SaleItems.Sum(si => si.Quantity);

            return delivered - sold;
        }

        //za sale razor
        public async Task<List<Item>> SearchItemsAsync(string searchTerm)
        {
            return await _context.Items
                .Where(i => i.Name.ToLower().Contains(searchTerm.ToLower()))
                .ToListAsync();
        }
    }
}
