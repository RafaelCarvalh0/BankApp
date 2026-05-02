using BankApp.Data;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Data.Repositories
{
    public class DatabaseCleaner //: IDatabaseCleaner
    {
        private readonly BankAppDbContext _dbContext;

        public DatabaseCleaner(BankAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CleanTablesAsync()
        {
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Credentials");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Pix");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Titulo");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Chave");
        }

        public async Task CleanAllTablesAsync()
        {
            // Exclui todas as tabelas!
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Credentials");
            await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Versions");
        }

        public void DeleteDatabase()
        {
            // Exclui o banco de dados
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "bankapp.db3");

            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
