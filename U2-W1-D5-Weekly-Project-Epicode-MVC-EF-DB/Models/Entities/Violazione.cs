using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities
{
    public class Violazione
    {


        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Descrizione { get; set; }

        
       [InverseProperty(nameof(Verbale.Violazione))]
         public List<Verbale> Verbali { get; set; }





    }
}
