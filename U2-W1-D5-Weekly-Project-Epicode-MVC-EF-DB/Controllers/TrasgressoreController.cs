using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.ViewModels;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Controllers
{
    public class TrasgressoreController : Controller
    {
        private readonly TrasgressoreService _trasgressoreService;
        private readonly ViolazioneService _violazioneService;
        private readonly VerbaleService _verbaleService;

        public TrasgressoreController(
            TrasgressoreService trasgressoreService,
            ViolazioneService violazioneService,
            VerbaleService verbaleService)
        {
            _trasgressoreService = trasgressoreService;
            _violazioneService = violazioneService;
            _verbaleService = verbaleService;
        }

        public async Task<IActionResult> Create()
        {
            var vm = new TrasgressoreCreateViewModel
            {
                DataViolazione = DateTime.Today,
                Violazioni = (await _violazioneService.GetViolazioniAsync())
                    .Select(v => new SelectListItem { Value = v.Id.ToString(), Text = v.Descrizione })
                    .ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSave(TrasgressoreCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Violazioni = (await _violazioneService.GetViolazioniAsync())
                    .Select(v => new SelectListItem { Value = v.Id.ToString(), Text = v.Descrizione })
                    .ToList();
                return View("Create", vm);
            }

            var trasgressore = new Trasgressore
            {
                Id = Guid.NewGuid(),
                Nome = vm.Nome,
                Cognome = vm.Cognome,
                Indirizzo = vm.Indirizzo,
                Citta = vm.Citta,
                CAP = vm.CAP,
                CF = vm.CF
            };

            await _trasgressoreService.CreateTrasgressoreAsync(trasgressore);

            var verbale = new Verbale
            {
                Id = Guid.NewGuid(),
                IdTrasgressore = trasgressore.Id,
                IdViolazione = vm.ViolazioneId,
                DataViolazione = vm.DataViolazione,
                IndirizzoViolazione = trasgressore.Indirizzo,
                NominativoAgente = "Da inserire",
                DataTrascrizioneVerbale = DateTime.Now,
                Importo = 0,
                DecurtamentoPunti = 0
            };

            await _verbaleService.CreateVerbaleAsync(verbale);

            return RedirectToAction("Create");
        }
    }
}
