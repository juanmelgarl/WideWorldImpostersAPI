using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Repository;

namespace WideWorldImpostersAPI.Service
{
    public class PersonCommandService : IpersonCommandService
    {
        private readonly IPersonRepository _repo;
        public PersonCommandService(IPersonRepository repo)
        {
            _repo = repo;
        }
        public async Task<PersonResponse> CrearAsync(CreatePersonRerquestDto dto)
        {
            byte[]? photoBytes = null;
            if (dto.Photo != null)
            {
                using (var ms = new MemoryStream())
                {
                    await dto.Photo.CopyToAsync(ms);
                    photoBytes = ms.ToArray();
                }
            }
            var person = new Person
            {
                FaxNumber = dto.FaxNumber,
                FullName = dto.FullName,
                PreferredName = dto.PreferredName,
                UserPreferences = dto.UserPreferences,
                PhoneNumber = dto.PhoneNumber,
                LogonName = dto.LogonName,
                LastEditedBy = dto.LastEditedBy,
                EmailAddress = dto.EmailAddress,
                Photo = photoBytes
            };
            await _repo.Add(person);
            await _repo.Save();
            return new PersonResponse
            {
                Photo = person.Photo,
                FaxNumber = person.FaxNumber,
                EmailAddress = person.EmailAddress,
                FullName = person.FullName,
                HashedPassword = person.HashedPassword,
                IsEmployee = person.IsEmployee,
                LogonName = person.LogonName,
                PhoneNumber = person.PhoneNumber,
                PreferredName = person.PreferredName,
                UserPreferences = person.UserPreferences,
                PersonId = person.PersonId,
                IsSystemUser = person.IsSystemUser,
                SearchName = person.SearchName,
                IsExternalLogonProvider = person.IsExternalLogonProvider,
                IsPermittedToLogon = person.IsPermittedToLogon,
                IsSalesperson = person.IsSalesperson,

            };
        }
        public async Task<bool> ActualizarAsync(int id, UpdatePersonDto dto)
        {
            byte[]? photoBytes = null;
            if (dto.Photo != null)
            {
                using (var ms = new MemoryStream())
                {
                    await dto.Photo.CopyToAsync(ms);
                    photoBytes = ms.ToArray();
                }
            }
            var person = await _repo.GetForID(id);
            if (person == null)
            {
                return false;
            }
            person.FaxNumber = dto.FaxNumber;
            person.FullName = dto.FullName;
            person.PhoneNumber = dto.PhoneNumber;
            person.LogonName = dto.LogonName;
            person.EmailAddress = dto.EmailAddress;
            person.PreferredName = dto.PreferredName;
            person.UserPreferences = dto.UserPreferences;
            person.Photo = photoBytes;
            await _repo.Update(person);
            await _repo.Save();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var person = await _repo.GetForID(id);
            if (person == null)
            {
                return false;
            }
            await _repo.Delete(person);
            await _repo.Save();
            return true;
        }

    }
}
