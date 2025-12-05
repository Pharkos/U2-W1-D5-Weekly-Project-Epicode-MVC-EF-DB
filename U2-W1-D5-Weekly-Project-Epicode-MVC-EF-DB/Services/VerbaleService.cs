using AspNetCoreGeneratedDocument;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services
{
    public class VerbaleService : ServiceBase
    {
        protected readonly VerbaliDbContext _verbaliDbContext;

        public VerbaleService(VerbaliDbContext verbaliDbContext) : base(verbaliDbContext)
        {
            _verbaliDbContext = verbaliDbContext;
        }

        protected async Task<bool> SaveAsync()
        {
            bool result = false;

            try
            {
                result = await _verbaliDbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public async Task<List<Verbale>> GetVerbaliAsync()
        {
            List<Verbale> verbali = await _verbaliDbContext.Verbali
                .Include(v => v.Trasgressore)
                .Include(v => v.Violazione)
                .AsNoTracking()
                .ToListAsync();

            return verbali;
        }

        public async Task<bool> CreateVerbaleAsync(Verbale verbale)
        {
            _verbaliDbContext.Verbali.Add(verbale);
            return await SaveAsync();
        }
    }
}
