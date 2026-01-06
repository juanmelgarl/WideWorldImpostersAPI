using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Repository
{
    public interface IwideworldRepository
    {
        Task<List<Country>> GetAll(PaginationRequest pagination);
        Task<Country?> GetforId(int id);
        Task<List<Country>> FiltrarNombre(string nombre, PaginationRequest pagination);
        Task<List<Country>> OrdenarASC(PaginationRequest pagination);
        Task<List<Country>> OrdenarDesc(PaginationRequest pagination);
        Task Save();
        Task Add(Country country);
        Task Update(Country country);
        Task Delete(Country country);
        Task UpdatePatch(Country country);
    }
}
