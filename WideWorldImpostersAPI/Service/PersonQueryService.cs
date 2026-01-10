using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;
using WideWorldImpostersAPI.Repository;

namespace WideWorldImpostersAPI.Service
{
    public class PersonQueryService : IpersonQueryService
    {
        private readonly IPersonRepository _repo;
        public PersonQueryService(IPersonRepository repo) => _repo = repo;

        public async Task<List<PersonResponse?>> GetAsync(PaginationRequest pagination)
            => (await _repo.GetAll(pagination)).Select(ToResponse).ToList();

        public async Task<PersonResponse?> GetIdAsync(int id)
            => ToResponse(await _repo.GetForID(id));

        public async Task<List<PersonResponse>> FiltrarAsync(string nombre, PaginationRequest pagination)
            => (await _repo.Filtrarpornombre(nombre, pagination)).Select(ToResponse).ToList();

        public async Task<List<PersonResponse>> OrdenarAscAsync(PaginationRequest pagination)
            => (await _repo.OrdenarAsc(pagination)).Select(ToResponse).ToList();

        public async Task<List<PersonResponse>> OrdenarDescAsync(PaginationRequest pagination)
            => (await _repo.OrdenarDesc(pagination)).Select(ToResponse).ToList();

        private PersonResponse ToResponse(Person c) => new PersonResponse
        { 
           
            
            FullName = c.FullName,
            EmailAddress = c.EmailAddress,
             FaxNumber = c.FaxNumber,
              HashedPassword = c.HashedPassword,
               IsEmployee = c.IsEmployee,
               PersonId = c.PersonId,
                IsSystemUser = c.IsSystemUser,
                 LogonName = c.LogonName,
                  UserPreferences = c.UserPreferences, 
                     PreferredName = c.PreferredName,
        };
    }
}
