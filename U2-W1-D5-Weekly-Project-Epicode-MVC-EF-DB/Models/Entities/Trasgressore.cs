using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities
{
    public class Trasgressore
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nome { get; set; }

        [Required]
        [MaxLength(100)]
        public string Cognome { get; set; }

        [Required]
        [MaxLength(50)]
        public string Indirizzo { get; set; }

        [Required]
        [MaxLength(20)]
        public string Citta { get; set; }

        [Required]
        [Range(0, 99999)]
        public int CAP { get; set; }

        [Required]
        [MaxLength(16)]
        public string CF { get; set; }

        
        [InverseProperty(nameof(Verbale.Trasgressore))]
        public List<Verbale> Verbali { get; set; }



    }
}
