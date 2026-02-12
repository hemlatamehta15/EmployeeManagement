using AutoMapper;
using EmployeeApp.Application.DTOS;
using EmployeeApp.Core.Entities;
using EmployeeApp.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeApp.Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<EmployeeService> _logger;
        public EmployeeService(IEmployeeRepository repo, IMapper mapper, ILogger<EmployeeService> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<EmployeeDto>> GetEmployees()
        {
            try
            {
                _logger.LogInformation("Called GetEmployees");
                var data = await _repo.GetAllAsync();
                return _mapper.Map<List<EmployeeDto>>(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching Employee from repository.");
                throw;
            }
        }
        public async Task<EmployeeDto> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Called GetByIdAsync");
                var data = await _repo.GetByIdAsync(id);
                return _mapper.Map<EmployeeDto>(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching Employee by Id.");
                throw;
            }
        }

        public async Task AddAsync(EmployeeDto employeeDto)
        {
            try
            {
                _logger.LogInformation("Called AddAsync");
                Employee employee = _mapper.Map<Employee>(employeeDto);
                await _repo.AddAsync(employee);
            
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while AddAsync.");
                throw;
            }
        }

        public async Task UpdateAsync(EmployeeDto employeeDto)
        {
            try
            {
                _logger.LogInformation("Called UpdateAsync");
                Employee employee = _mapper.Map<Employee>(employeeDto);
                await _repo.UpdateAsync(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while UpdateAsync.");
                throw;
            }
        }
    }
}