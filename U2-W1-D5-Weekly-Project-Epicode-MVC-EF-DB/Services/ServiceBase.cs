using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services
{
    public abstract class ServiceBase
    {

        protected readonly VerbaliDbContext _verbaliDbContext;

        protected ServiceBase(VerbaliDbContext verbaliDbContext)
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





    }
}
