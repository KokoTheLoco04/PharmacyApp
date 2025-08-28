using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;

namespace PharmacyApp.Services
{
    public class IncomeService
    {
        private readonly AppDbContext _context;
        public IncomeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Income>> GetByUserAsync(int userId)
        {
            return await _context.Incomes
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }

        public async Task AddIncomeAsync(Income income)
        {
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateIncomeAsync(Income income)
        {
            var existingIncome = await _context.Incomes.FindAsync(income.Id);

            if (existingIncome == null)
            {
                throw new Exception("Income not found");
            }

            existingIncome.Amount = income.Amount;
            existingIncome.Date = income.Date;
            existingIncome.Description = income.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteIncomeAsync(int incomeId)
        {
            var income = await _context.Incomes.FindAsync(incomeId);

            if (income != null)
            {
                _context.Incomes.Remove(income);
                await _context.SaveChangesAsync();
            }
        }
    }
}
