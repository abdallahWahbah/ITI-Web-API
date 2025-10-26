using _1_API_Basics.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _1_API_Basics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BindController : ControllerBase
    {
        // BINDING CUSTOMIZATION


        // Binding primitive type
        // ("Route Data" then "Query string")
        // the controller will search for the primitive params
        // first in
        // "Route Data" (query params: /api/bind/1/ahmed)
        // if not exist, search in
        // "query string" (/api/bind?id=1&name=ahmed)
        [HttpGet("{id:int}/{name:alpha}")]
        public IActionResult Get1(int id, string name)
        {
            return Ok(); 
        }

        


        // Binding Complex type
        // will search in the "body" for complex type
        [HttpPost]
        public IActionResult Add(Employee emp, string name) // emp from the "body", name from "route data" or "query string"
        { // debug and use postman to see name & emp
            return Ok();
        }




        // you can accept complex in "route" or "query" (not recommended)
        [HttpGet("{name}/{address}/{salary}")]
        public IActionResult Get2([FromRoute]Employee emp)
        { // use postman to test >>> try using Route (query param) or query string
            return Ok();
        }
        // you can accept primitive from body (not recommended) (but you can accept only one thing from body)
        [HttpPost("body/{id}")]
        public IActionResult Post2([FromBody]string name)
        {
            return Ok();
        }
    }
}
