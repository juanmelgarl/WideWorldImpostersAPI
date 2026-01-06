using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Repository
{
    public class WideworldRepository : IwideworldRepository
    {
        private readonly WideWorldImportersContext _dbcontext;

        public WideworldRepository(WideWorldImportersContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<List<Country>> GetAll([FromQuery]PaginationRequest pagination)
        {
            return await _dbcontext.Countries
                .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync();
        }
        public async Task<List<Country>> FiltrarNombre(string nombre,PaginationRequest pagination)
        {
            
                return await _dbcontext.Countries.Where(c => c.CountryName.Contains(nombre))
                    .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                    .Take(pagination.Pagesize)
                    .ToListAsync();
  
        }
        public async Task<List<Country>> OrdenarASC(PaginationRequest pagination)
        {
            return await _dbcontext.Countries.OrderBy(c => c.CountryId)
                .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync();

        }
        public async Task<List<Country>> OrdenarDesc(PaginationRequest pagination)
        {
            return await _dbcontext.Countries.OrderByDescending(c => c.CountryId)
                .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync();
        }
        public async Task<Country?> GetforId(int id)
        {
            return await _dbcontext.Countries.FirstOrDefaultAsync(c => c.CountryId == id);
        }
        public async Task Add(Country country)
        {
             await _dbcontext.Countries.AddAsync(country);
        }
        public async Task Delete(Country country)
        {
             _dbcontext.Countries.Remove(country);
        }
        public async Task Update(Country country)
        {
            _dbcontext.Countries.Update(country);
        }
        public async Task Save()
        {
            await _dbcontext.SaveChangesAsync();
        }
        public async Task UpdatePatch(Country country)
        {
            _dbcontext.Countries.Update(country);
        }

    }
}
