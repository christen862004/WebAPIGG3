using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIGG3.Dtos;
using WebAPIGG3.Models;

namespace WebAPIGG3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly StepsContext context;

        public EmployeeController(StepsContext context)
        {
            this.context = context;
        }
        [HttpGet("{id:int}")]//api/Employee/1
        public IActionResult DEtails(int id)
        {
            
            EmpWithDdeptNAmeDTO? empDto = context.Employees
                .Include(e => e.Department)
                .Select(e => new EmpWithDdeptNAmeDTO() { EmpID = e.Id, EmpName = e.Name, DeptName = e.Department.Name })
                .FirstOrDefault(e => e.EmpID == id);
            
            return Ok(empDto);
            //Employee emp = context.Employees.Include(e => e.Department)
            //    .FirstOrDefault(e => e.Id == id);
            ////declare dto
            //EmpWithDdeptNAmeDTO empDto = new EmpWithDdeptNAmeDTO();
            ////mapping
            //empDto.EmpName = emp.Name;
            //empDto.EmpID = emp.Id;
            //empDto.DeptName = emp.Department.Name;
            //return dto

            //return Ok(emp);//sreialization json
        }
    }
}
