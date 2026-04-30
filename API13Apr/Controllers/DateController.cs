using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API13Apr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DateController : ControllerBase
    {
        // GET: api/<DateController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        /*esempio di json
        {
           "id":12,
           "codice:":"quello che vuoi"
        }
        */


        // GET api/<DateController>/5
        /*[HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }*/

        // GET api/<DateController>/5
        [HttpGet("{id},{codice}")]
        public string Get(int id, string codice)
        {
            return "value codice-->" + codice + "\n\r valore id-->" + id;
        }

        // POST api/<DateController>
        [HttpPost]
        public string Post([FromBody] string value)
        {
            return "hai postato il VALORE-->" + value;
        }

        // PUT api/<DateController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<DateController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
