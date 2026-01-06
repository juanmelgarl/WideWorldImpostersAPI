using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Repository
{
    public class PersonRepository : IPersonRepository
    {
        public readonly WideWorldImportersContext _dbcontext;

        public PersonRepository(WideWorldImportersContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<List<Person>> GetAll([FromQuery] PaginationRequest pagination)
        {
            return await _dbcontext.People
                .Skip((pagination.PageNumber - 1)  * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync();
        }
        public async Task<Person> GetForID(int id)
        {
            return await _dbcontext.People.FirstOrDefaultAsync(c => c.PersonId == id);
        }
        public async Task Add(Person person)
        {
            await _dbcontext.People.AddAsync(person);
        }
        public async Task Delete(Person person)
        {
            _dbcontext.People.Remove(person);
        }
        public async Task Update(Person person)
        {
            _dbcontext.People.Update(person);
        }
        public async Task Save()
        {
            await _dbcontext.SaveChangesAsync();
        }
        public async Task<List<Person>> Filtrarpornombre(string nombre,[FromQuery]PaginationRequest pagination)
        {
            return await _dbcontext.People.Where(c => c.FullName.Contains(nombre))
                .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync();
        }
        public async Task<List<Person>> OrdenarAsc([FromQuery]PaginationRequest pagination )
        {
            return await _dbcontext.People.OrderBy(c => c.PersonId)
                .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync();
        }
        public async Task<List<Person>> OrdenarDesc([FromQuery] PaginationRequest pagination)
        {
            return await _dbcontext.People.OrderByDescending(c => c.PersonId)
                .Skip((pagination.PageNumber - 1) * pagination.Pagesize)
                .Take(pagination.Pagesize)
                .ToListAsync ();
        }

    }
}
