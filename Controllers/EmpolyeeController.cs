using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using todoApp.Data;
using todoApp.Model.Entities;
using todoApp.Model.DTOs;

namespace todoApp.Controllers
{
    [Route("api/employee")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public EmployeeController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var allEmployees = await dbContext.Employees.ToListAsync();
                return Ok(allEmployees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching employees.", error = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] AddEmployeeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var employee = new Employee()
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Salary = dto.Salary
                };

                await dbContext.Employees.AddAsync(employee);
                await dbContext.SaveChangesAsync();

                return CreatedAtAction(nameof(GetAllEmployees), new { id = employee.Id }, employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to add employee.", error = ex.Message });
            }
        }

                [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var employee = await dbContext.Employees.FindAsync(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found." });

                // Update fields
                employee.Name = dto.Name;
                employee.Email = dto.Email;
                employee.Phone = dto.Phone;
                employee.Salary = dto.Salary;

                await dbContext.SaveChangesAsync();
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update employee.", error = ex.Message });
            }
        }

    }
}
