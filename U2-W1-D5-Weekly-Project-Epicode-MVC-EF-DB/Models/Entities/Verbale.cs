using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities
{
    public class Verbale
    {


        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime DataViolazione { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string IndirizzoViolazione { get; set; }

        [Required]
        [MaxLength(50)]
        public string NominativoAgente { get; set; }

        [Required]
        public DateTime DataTrascrizioneVerbale { get; set; } = DateTime.Now;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Importo { get; set; }

        [Required]
        [Range(0, 20)]
        public int DecurtamentoPunti { get; set; }

        [Required]
        public Guid IdTrasgressore { get; set; }

        [ForeignKey(nameof(IdTrasgressore))]
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public Trasgressore Trasgressore { get; set; }

        [Required]
        public Guid IdViolazione { get; set; }

        [ForeignKey(nameof(IdViolazione))]
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public Violazione Violazione { get; set; }



    }
}
