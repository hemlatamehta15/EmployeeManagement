using EmployeeApp.Application.DTOS;
using EmployeeApp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApp.Web.Controllers
{
    public class EmployeeSalaryController : Controller
    {
        private readonly EmployeeSalaryService _salaryService;
        private readonly ILogger<EmployeeSalaryController> _logger;

        public EmployeeSalaryController(EmployeeSalaryService salaryService, ILogger<EmployeeSalaryController> logger)
        {
            _salaryService = salaryService;
            _logger = logger;
        }
        // GET: Add Salary
        public IActionResult AddSalary(int employeeId)
        {
            EmployeeSalaryDto model = new EmployeeSalaryDto();
            try
            {
                _logger.LogInformation("Add salary for employee method called.");
                model = new EmployeeSalaryDto
                {
                    EmployeeId = employeeId,
                    SalaryDate = DateTime.Today
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in AddSalary");
            }
            return View(model);
        }

        // POST: Add Salary
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSalary(EmployeeSalaryDto model)
        {
            try
            {
                _logger.LogInformation("Add salary for employee post method called.");
                if (!ModelState.IsValid)
                    return View(model);
                int year = model.SalaryDate.Year;
                int month = model.SalaryDate.Month;

                bool exists = await _salaryService
                    .SalaryExistsAsync(model.EmployeeId, year, month);

                if (exists)
                {
                    ModelState.AddModelError(
                        "",
                        "Salary for this employee and month already exists."
                    );
                    return View(model);
                }
                await _salaryService.AddAsync(model);
                return RedirectToAction("Index", "Employee");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in AddSalary post method");
                return View(model);
            }
        }
        // Load salary modal (Partial View)
        public async Task<IActionResult> CurrentYearSalary(int employeeId)
        {
            List<EmployeeSalaryDto> salaries = new List<EmployeeSalaryDto>();
            try
            {
                _logger.LogInformation("Called CurrentYearSalary method.");
                salaries = await _salaryService
            .GetCurrentYearSalaryAsync(employeeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in CurrentYearSalary");
            }
            return PartialView("_EmployeeSalaryList", salaries);
        }
    }
}
