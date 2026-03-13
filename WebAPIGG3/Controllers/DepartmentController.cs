using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIGG3.Models;

namespace WebAPIGG3.Controllers
{
    //api/Department
    [Route("api/[controller]")]
    [ApiController]//binding - valiadtion
    public class DepartmentController : ControllerBase
    {
        private readonly StepsContext context;

        public DepartmentController(StepsContext _context)
        {
            context = _context;
        }

        [HttpGet]//api/DEpartment Get
        [Authorize]
        public IActionResult ShowAll()
        {
            List<Department> DeptList = context.Departments.ToList();
            return Ok(DeptList);//wrap data inside respo with status code 200B
        }
        /*
         * Binding primtive ==>Route Value, Query string
         *         object   ==>Req Body
         */
        [HttpGet("{id:int}")]//api/Department/1 get  
        public IActionResult GetById(int id)
        {
            Department dept= context.Departments.FirstOrDefault(d => d.Id == id);
            GeneralResponse response = new GeneralResponse();
            if (dept != null)
            {
                response.IsSuccess = true;
                response.Data = dept;
            }
            else
            {
                response.IsSuccess = false;
                response.Data = "Departnment Not Found";
            }
            return Ok(response);
        }

        [HttpGet("{name:alpha}")]//api/Department/front
        public IActionResult GetByName(string name)
        {
            Department dept = 
                context.Departments.FirstOrDefault(d => d.Name.Contains(name));
            if (dept != null)
                return Ok(dept);
            return BadRequest("Id Invalid");
        }

        [HttpPost]
        public IActionResult Add(Department deptFromRequest)
        {
           if (ModelState.IsValid)
            {
                context.Departments.Add(deptFromRequest);
                context.SaveChanges();
               //return Ok("Created");//done success
               // return Created($"http://localhost:46440/api/department/{deptFromRequest.Id}",deptFromRequest);
                return CreatedAtAction("GetById",new { id= deptFromRequest.Id},deptFromRequest);
            }
            return BadRequest(ModelState);
        }
        //api/department/1  put 
        [HttpPut("{id:int}")]//prmitove url + complex req body
        public IActionResult Edit(int id,Department depFromRequest)
        {
            if(ModelState.IsValid)
            {
                Department deptFromDb = context.Departments.FirstOrDefault(d => d.Id == id);
                deptFromDb.Name = depFromRequest.Name;
                deptFromDb.ManagerName = depFromRequest.ManagerName;
                context.SaveChanges();
                return NoContent();
            }
            return BadRequest(ModelState);
        }


        [HttpDelete("{id:int}")]
        public IActionResult remove(int id)
        {
            Department deptFromDb = context.Departments.FirstOrDefault(d => d.Id == id);
            try
            {
                //soft delete update
                context.Departments.Remove(deptFromDb);
                context.SaveChanges();
                return NoContent();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
    }
}
