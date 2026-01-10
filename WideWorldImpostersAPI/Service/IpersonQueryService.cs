using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Service
{
    public interface IpersonQueryService
    {
        Task<List<PersonResponse?>> GetAsync(PaginationRequest pagination);
        Task<PersonResponse> GetIdAsync(int id);
        Task<List<PersonResponse>> FiltrarAsync(string nombre, PaginationRequest pagination);
        Task<List<PersonResponse>> OrdenarAscAsync(PaginationRequest pagination);
        Task<List<PersonResponse>> OrdenarDescAsync(PaginationRequest pagination);
    }
}
