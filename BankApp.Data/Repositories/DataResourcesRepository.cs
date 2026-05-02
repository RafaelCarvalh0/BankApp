using Microsoft.EntityFrameworkCore;

namespace BankApp.Data.Repositories
{
    public class DataResourcesRepository //: IDataResourcesRepository
    {
        private readonly BankAppDbContext _context;

        public DataResourcesRepository(BankAppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task SaveAppVersions(/*BankApp.Core.Models.Version version*/)
        {
            //await _context.Versions.AddAsync(version);
            await _context.SaveChangesAsync();
        }

        //public async Task<BankApp.Core.Models.Version> LoadAppVersion()
        //{
        //    return await _context.Versions.FirstOrDefaultAsync();
        //}

        //public async Task SaveLoginCredentials(Credential credential)
        //{
        //    await _context.Credential.AddAsync(credential);
        //}

        //public async Task<IEnumerable<Product>> GetAllAsync()
        //{
        //    return await _context.Products.ToListAsync();
        //}

    }
}
