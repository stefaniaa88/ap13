using API13Apr.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API13Apr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentaleController : ControllerBase
    {

        private IConfiguration _configuration { get; }
        public DocumentaleController(IConfiguration configuration)
        {
            _configuration = configuration;
        }//costruttore


        private string getEstensione(IFormFile FormFile)
        {
            string risultato = "";
            string nomeFile = FormFile.FileName;
            int i = nomeFile.LastIndexOf(".");
            if (i > 0)
            {
                risultato = nomeFile.Substring(i + 1);
            }
            else
            {
                string sContentType = FormFile.ContentType;
                switch (sContentType)
                {
                    case "application/jpeg":
                        risultato = "jpg";
                        break;
                    case "application/pdf":
                        risultato = "pdf";
                        break;
                    case "application/text":
                        risultato = "txt";
                        break;
                }//switch
            }//if su estensione file
            return risultato;
        }//getEstensione
        foreach (var file in files);
        
  string sNomeFile = Guid.NewGuid().ToString();
        //ci serve mettere la giusta estensione del file
        string sEstensioneFile = getEstensione(file);
  using (var stream = new FileStream(sCartella+"//"+ sNomeFile+"."+sEstensioneFile, FileMode.Create))
  {
    //scrivo il file su disco nella cartella
    file.CopyTo(stream);
   }//foreeach
