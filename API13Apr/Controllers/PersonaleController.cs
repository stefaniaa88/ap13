using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API13Apr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaleController : ControllerBase
    {
    //Metodo per testare se l'API è funzionante
    [HttpGet]
        public string VerificaApi()
        {
            return "API funzionante";
        }//VerificaApi

    [HttpGet("get2")]
    public string get2() {
      return "get 2";
    }

    //Metodo per testare Ora esatta
    [HttpPost("OraEsatta")]  //
        public string OraEsatta()
        {
            return "Ora esatta -->"+DateTime.Now.ToString("HH:mm:ss");
        }//OraEsatta

        //Metodo tipo Echo
        [HttpGet("Echo")]
        public string Echo(string x)
        {
            return "Echo -->" + x;
        }//Echo

    }//fineControllore
}//name space

