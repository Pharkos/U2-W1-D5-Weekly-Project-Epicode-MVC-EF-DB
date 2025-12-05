using Microsoft.EntityFrameworkCore;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services
{
    public class TrasgressoreService : ServiceBase
    {
        public TrasgressoreService(VerbaliDbContext verbaliDbContext) : base(verbaliDbContext)
        {
        }

        
        public async Task<List<Trasgressore>> GetTrasgressoriAsync()
        {
            return await _verbaliDbContext.Trasgressori.AsNoTracking().ToListAsync();
        }

        
        public async Task<bool> CreateTrasgressoreAsync(Trasgressore trasgressore)
        {
            _verbaliDbContext.Trasgressori.Add(trasgressore);
            return await SaveAsync();
        }
    }
}
