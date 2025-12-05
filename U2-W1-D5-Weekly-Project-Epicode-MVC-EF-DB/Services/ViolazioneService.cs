using Microsoft.EntityFrameworkCore;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services
{
    public class ViolazioneService : ServiceBase
    {
        public ViolazioneService(VerbaliDbContext verbaliDbContext) : base(verbaliDbContext)
        {
        }

        public async Task<List<Violazione>> GetViolazioniAsync()
        {
            return await _verbaliDbContext.Violazioni.AsNoTracking().ToListAsync();
        }
    }
}
