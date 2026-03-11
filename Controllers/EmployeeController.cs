using CosmosCrud.DTOs;
using CosmosCrud.Models;
using CosmosCrud.Services;
using Microsoft.AspNetCore.Mvc;

namespace CosmosCrud.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly CosmosService _service;

        public EmployeeController(CosmosService service)
        {
            _service = service;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] EmployeeDTO emp)
        {
            try
            {
                Employee _emp = new Employee
                {
                    id = Guid.NewGuid().ToString(),
                    Name = emp.Name,
                    Role = emp.Role,
                    PhoneNumber = emp.PhoneNumber
                };

                await _service.AddEmployee(_emp);
                return Ok(_emp);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{name}")]
        public async Task<List<Employee>> GetByName(string name)
        {
            return await _service.GetEmployeesByName(name);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteEmployee(id);
            return Ok();
        }
    }
}
