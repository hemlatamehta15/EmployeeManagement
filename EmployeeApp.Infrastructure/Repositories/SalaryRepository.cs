using EmployeeApp.Core.Entities;
using EmployeeApp.Core.Interfaces;
using EmployeeApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeApp.Infrastructure.Repositories
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SalaryRepository> _logger;
        public SalaryRepository(AppDbContext context,ILogger<SalaryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<List<EmployeeSalary>> GetCurrentYearSalaryAsync(int employeeId)
        {
            try
            {
                _logger.LogInformation("Called GetCurrentYearSalaryAsync");
                int year = DateTime.Now.Year;

                return await _context.EmployeeSalaries
                    .Where(s => s.EmployeeId == employeeId &&
                                s.SalaryDate.Year == year)
                    .OrderBy(s => s.SalaryDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while fetching EmployeeSalaries in GetCurrentYearSalaryAsync method.");
                throw;
            }
        }

        public async Task AddAsync(EmployeeSalary salary)
        {
            try
            {
                _logger.LogInformation("Called AddAsync");
                _context.EmployeeSalaries.Add(salary);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while adding EmployeeSalaries in AddAsyncmethod.");
                throw;
            }
        }
        public async Task<bool> SalaryExistsAsync(int employeeId, int year, int month)
        {
            try
            {
                _logger.LogInformation("Called SalaryExistsAsync");
                return await _context.EmployeeSalaries.AnyAsync(s =>
                s.EmployeeId == employeeId &&
                s.SalaryDate.Year == year &&
                s.SalaryDate.Month == month);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while checking EmployeeSalaries in SalaryExistsAsync method.");
                throw;
            }
        }
    }
}
