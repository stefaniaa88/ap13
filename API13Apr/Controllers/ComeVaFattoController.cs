using API13Apr.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API13Apr.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class ComeVaFattoController : ControllerBase //derivato dalla classe controllerbase
  {
    public ComeVaFattoController() { 
      //il nostro costruttore
    }
    //qui metteremo tutte le nostre fottute API/metodi
    
    [HttpGet("test")]//modi formalmente corretto di definire una API
    public ActionResult<string> test()
    {
      //return "metodo get rest ma non restful";
      return Ok("api funzionanti");
    }//test

    //dobbiamo scrivere una API che riceve un json che contiene nome,cognome, codicefiscale,email
    //lo inserisce nel db e ritorna true/false

    

    [HttpPost("Nuovo")]
    public ActionResult<string> Inserisci_Persona([FromBody] Persona p) { 
     string sResult= "";
      //devo fare le mie operazioni
     return Ok(sResult);
    }//Inserisci_Persona

    [HttpPost("Nuovo_FromPost")]
    public ActionResult<string> Inserisci_Persona_Form([FromForm] Persona p)
    {
            //devo fare le mie operazioni
            return Ok(p);
    }//Inserisci_Persona

    [HttpPost("Nuovo_FromPostGenerico")]
    public ActionResult<string> Inserisci_Persona_Generico()
    {
            //devo fare le mie operazioni
            var formCollection =  Request.ReadFormAsync();
      var files = Request.Form.Files;

      string sCognome= Request.Form["cognome"].ToString();
      string sNome = Request.Form["Nome"].ToString();
      return Ok(sCognome+"||"+sNome);
    }//Inserisci_Persona



    //tutte le nostre api
  }//end controller





}//end namespace
