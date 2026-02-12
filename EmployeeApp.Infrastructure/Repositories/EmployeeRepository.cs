using EmployeeApp.Core.Entities;
using EmployeeApp.Core.Interfaces;
using EmployeeApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeApp.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EmployeeRepository> _logger;
        public EmployeeRepository(AppDbContext context, ILogger<EmployeeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Called GetAllAsync");
                return await _context.Employees.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while fetching Employees in GetAllAsync method.");
                throw;
            }
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Called GetByIdAsync");
                return await _context.Employees.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while fetching Employees in GetByIdAsync method.");
                throw;
            }
        }

        public async Task AddAsync(Employee employee)
        {
            try
            {
                _logger.LogInformation("Called AddAsync");
                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while adding Employees in AddAsync method.");
                throw;
            }
        }

        public async Task UpdateAsync(Employee employee)
        {
            try
            {
                _logger.LogInformation("Called UpdateAsync");
                _context.Employees.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while Update Employees in UpdateAsync method.");
                throw;
            }
        }
    }
}
