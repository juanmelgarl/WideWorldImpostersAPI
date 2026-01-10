using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;

namespace WideWorldImpostersAPI.Service
{
    public interface IpersonCommandService
    {
        Task<PersonResponse> CrearAsync(CreatePersonRerquestDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ActualizarAsync(int id, UpdatePersonDto dto);
    }
}
