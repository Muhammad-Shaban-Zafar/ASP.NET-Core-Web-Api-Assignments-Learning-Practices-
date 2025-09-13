using ASP.NETCoreWebApiCrudWithSwagger.Data;
using ASP.NETCoreWebApiCrudWithSwagger.Models;
using ASP.NETCoreWebApiCrudWithSwagger.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCoreWebApiCrudWithSwagger.Controllers
{
    //LocalHost:xxxx/api/employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

        //getDataBaseFromDB
        private readonly ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {

            var Employee = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salery = addEmployeeDto.Salery
            };

            dbContext.Employees.Add(Employee);
            dbContext.SaveChanges();
            return Ok(Employee);
        }



        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployees = dbContext.Employees.ToList();
            if (allEmployees is null)
            {
                return NotFound();
            }
            return Ok(allEmployees);
        }



        [HttpGet]
        [Route ("{id:guid}")]
        public IActionResult GetEmployeesWithId(Guid id)
        {
            var employeeWithId = dbContext.Employees.Find(id);

            if (employeeWithId is null)
            {
                return NotFound();
            }
            return Ok(employeeWithId);
        }


        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {

            var employee = dbContext.Employees.Find(id);

            if (employee is null)
            {
                return NotFound();
            }


            employee.Name = updateEmployeeDto.Name;
            employee.Email = updateEmployeeDto.Email;
            employee.Phone = updateEmployeeDto.Phone;
            employee.Salery = updateEmployeeDto.Salery;

            dbContext.SaveChanges();
            return Ok(employee);
        }


        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employee = dbContext.Employees.Find(id);
  
            if (employee is null)
            {
                return NotFound();    
            }

            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();
            return Ok();
        }


    }
}
