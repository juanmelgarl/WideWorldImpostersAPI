using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Service
{
    public interface IpersonService
    {
        Task<List<PersonResponse?>> GetAsync(PaginationRequest pagination);
        Task<PersonResponse> GetIdAsync(int id);
        Task<PersonResponse> CrearAsync(CreatePersonRerquestDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ActualizarAsync(int id, UpdatePersonDto dto);
        Task<List<PersonResponse>> FiltrarAsync(string nombre, PaginationRequest pagination);
        Task<List<PersonResponse>> OrdenarAscAsync(PaginationRequest pagination);
        Task<List<PersonResponse>> OrdenarDescAsync(PaginationRequest pagination);
    }
}
