using Microsoft.AspNetCore.Mvc;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.ViewModels;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Controllers
{
    public class VerbaliController : Controller
    {
        private readonly VerbaleService _verbaleService;


        public VerbaliController(VerbaleService verbaleService)
        {
            _verbaleService = verbaleService;
            
        }


        public async Task<IActionResult> Index()
        {
            List<Verbale> verbale = await _verbaleService.GetVerbaliAsync();


            List<VerbaleViewModel> verbaleViewModels = verbale.Select(v =>
      new VerbaleViewModel()
      {
          Id = v.Id,
          DataViolazione = v.DataViolazione,
          IndirizzoViolazione = v.IndirizzoViolazione,
          NominativoAgente = v.NominativoAgente,
          DataTrascrizioneVerbale = v.DataTrascrizioneVerbale,
          Importo = v.Importo,
          DecurtamentoPunti = v.DecurtamentoPunti,
          // Trasgressore
          TrasgressoreNome = v.Trasgressore.Nome,
          TrasgressoreCognome = v.Trasgressore.Cognome,
          TrasgressoreCF = v.Trasgressore.CF,
          // Violazione
          ViolazioneDescrizione = v.Violazione.Descrizione


      }).ToList();


            return View(verbaleViewModels);
        }

        
    }
}
