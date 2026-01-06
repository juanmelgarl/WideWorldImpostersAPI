using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Repository
{
    public interface IPersonRepository
    {
         Task<List<Person>> GetAll(PaginationRequest pagination);
         Task<Person> GetForID(int id);
        Task<List<Person>> OrdenarAsc(PaginationRequest pagination);
        Task<List<Person>> OrdenarDesc(PaginationRequest pagination);
        Task<List<Person>> Filtrarpornombre(string nombre, PaginationRequest pagination);
        Task Save();
        Task Add(Person person);
        Task Update(Person person);
        Task Delete(Person person);

    }
}
