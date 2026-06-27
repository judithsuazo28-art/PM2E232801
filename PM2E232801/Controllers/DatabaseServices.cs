using SQLite;
using PM2E232801.Models;

namespace PM2E232801.Controllers
{
    public class DatabaseServices
    {
        SQLiteAsyncConnection _db;

        async Task Init()
        {
            if (_db != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "SitiosDB.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<Sitios>();
        }

        public async Task<List<Sitios>> ObtenerSitios()
        {
            await Init();
            return await _db.Table<Sitios>().ToListAsync();
        }

        public async Task<int> InsertarSitio(Sitios sitio)
        {
            await Init();
            return await _db.InsertAsync(sitio);
        }
    }
}