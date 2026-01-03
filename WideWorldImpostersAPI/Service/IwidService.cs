using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Pagination;

namespace WideWorldImpostersAPI.Service
{
    public interface IwidService
    {
        Task<List<CountryResponse>> Listar(PaginationRequest pagination);
        Task<CountryResponse> GetforId(int id);
        Task<CountryResponse?> Crear(CreateCountryRequest dto); 
        Task<bool> Delete(int id);
        Task<List<CountryResponse>> Filtrar(string nombre, PaginationRequest pagination);
        Task<List<CountryResponse>> OrdenarASC(PaginationRequest pagination);
        Task<List<CountryResponse>> OrdenarDesc(PaginationRequest pagination);

        Task<bool> ActualizarCountry(int id,UpdateRequestCountry dto);
    }
}
