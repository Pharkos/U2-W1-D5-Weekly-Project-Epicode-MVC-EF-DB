using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.ViewModels
{
    public class TrasgressoreCreateViewModel
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Indirizzo { get; set; }
        public string Citta { get; set; }
        public int CAP { get; set; }
        public string CF { get; set; }

        public Guid ViolazioneId { get; set; }
        public string Note { get; set; }
        public DateTime DataViolazione { get; set; }

        public List<SelectListItem> Violazioni { get; set; } = new List<SelectListItem>();
    }
}
