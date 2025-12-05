namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.ViewModels
{
    public class VerbaleViewModel
    {


        public Guid Id { get; set; }

        public DateTime DataViolazione { get; set; }

        public string IndirizzoViolazione { get; set; }

        public string NominativoAgente { get; set; }

        public DateTime DataTrascrizioneVerbale { get; set; }

        public decimal Importo { get; set; }

        public int DecurtamentoPunti { get; set; }

        // Trasgressore 
        public string TrasgressoreNome { get; set; }
        public string TrasgressoreCognome { get; set; }
        public string TrasgressoreCF { get; set; }

        // Violazione
        public string ViolazioneDescrizione { get; set; }


    }

}
