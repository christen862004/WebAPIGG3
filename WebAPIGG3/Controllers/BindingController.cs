using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIGG3.Models;

namespace WebAPIGG3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BindingController : ControllerBase
    {
        [HttpGet("{id:int}")]//api/bining?pageIndex=1&pagesize=10&name=sd  
        public IActionResult GetAll([FromQuery]FilterOptions obj,int id)//Custmize binding
        {
            return Ok();
        }


        [HttpGet("{age:int}/{name}")]//api/binding/12 | /api/bining/12/ahmed
        public IActionResult show(int age,string? name)//QS
        {
            return Ok($"age={age}\t name={name}");
        }
        [HttpPost]//api/bindding  ==>request boddy as json
        public IActionResult addd(Department dep)//,int id)
        {
            return Ok("succes");
        }
    }
}
