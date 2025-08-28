using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;

namespace PharmacyApp.Services
{
    public class PharmacyService
    {

        private readonly AppDbContext _context;

        public PharmacyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pharmacy>> GetAllPharmaciesWithUsersAsync()
        {
            return await _context.Pharmacies
                .Include(p => p.Users)                
                .ThenInclude(u => u.Incomes)     
                .Include(p => p.Users)
                .ThenInclude(u => u.Expenses)    
                .ToListAsync();
        }

        public async Task<List<Pharmacy>> GetAllPharmaciesAsync()
        {
            return await _context.Pharmacies
                .Include(p => p.Users)
                .ToListAsync();
        }

        public async Task<Pharmacy?> GetPharmacyByIdAsync(int id)
        {
            return await _context.Pharmacies
                .Include(p => p.Users)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddPharmacyAsync(Pharmacy pharmacy)
        {
            _context.Pharmacies.Add(pharmacy);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePharmacyAsync(Pharmacy pharmacy)
        {
            var existingPharmacy = await _context.Pharmacies.FindAsync(pharmacy.Id);

            if (existingPharmacy == null)
            {
                throw new Exception("Pharmacy not found");
            }

            _context.Pharmacies.Update(pharmacy);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePharmacyAsync(int id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);

            if (pharmacy != null)
            {
                _context.Pharmacies.Remove(pharmacy);
                await _context.SaveChangesAsync();
            }
        }
    }
}
