using Microsoft.AspNetCore.Mvc;
using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;
using WideWorldImpostersAPI.Repository;

namespace WideWorldImpostersAPI.Service
{
    public class PersonService : IpersonService
    {
        private readonly IPersonRepository _repo;

        public PersonService(IPersonRepository repo)
        {
            _repo = repo;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }
            var People = await _repo.GetForID(id);
            if (People == null)
            {
                return false;
            }
            await _repo.Delete(People);
            await _repo.Save();
            return true;

        }
        private PersonResponse ToResponse(Person c)
        {
            return new PersonResponse
            {
                EmailAddress = c.EmailAddress,
                FaxNumber = c.FaxNumber,
                FullName = c.FullName,
                HashedPassword = c.HashedPassword,
                IsEmployee = c.IsEmployee,
                IsExternalLogonProvider = c.IsExternalLogonProvider,
                IsPermittedToLogon = c.IsPermittedToLogon,
                IsSalesperson = c.IsSalesperson,
                IsSystemUser = c.IsSystemUser,
                LogonName = c.LogonName,
                PersonId = c.PersonId,
                PhoneNumber = c.PhoneNumber,
                Photo = c.Photo,
                PreferredName = c.PreferredName,
                SearchName = c.SearchName,
                UserPreferences = c.UserPreferences,
            };
        }

        public async Task<List<PersonResponse>> OrdenarAscAsync(PaginationRequest pagination)
        {
            var H = await _repo.OrdenarAsc(pagination);
            return H.Select(ToResponse).ToList();
        }
        public async Task<List<PersonResponse>> OrdenarDescAsync(PaginationRequest pagination)
        {
            var Person = await _repo.OrdenarDesc(pagination);
            return Person.Select(ToResponse).ToList();
        }


        public async Task<List<PersonResponse>> GetAsync(PaginationRequest pagination)
        {
            var People = await _repo.GetAll(pagination);
            return People.Select(c => new PersonResponse
            {
                EmailAddress = c.EmailAddress,
                FaxNumber = c.FaxNumber,
                FullName = c.FullName,
                HashedPassword = c.HashedPassword,
                IsEmployee = c.IsEmployee,
                IsExternalLogonProvider = c.IsExternalLogonProvider,
                IsPermittedToLogon = c.IsPermittedToLogon,
                IsSalesperson = c.IsSalesperson,
                IsSystemUser = c.IsSystemUser,
                LogonName = c.LogonName,
                PersonId = c.PersonId,
                PhoneNumber = c.PhoneNumber,
                Photo = c.Photo,
                PreferredName = c.PreferredName,
                SearchName = c.SearchName,
                UserPreferences = c.UserPreferences,

            }).ToList();
        }
        public async Task<PersonResponse> GetIdAsync(int id)
        {
            var Person = await _repo.GetForID(id);
            if (Person == null)
            {
                return null;
            }
            return new PersonResponse
            {
                EmailAddress = Person.EmailAddress,
                FaxNumber = Person.FaxNumber,
                FullName = Person.FullName,
                HashedPassword = Person.HashedPassword,
                IsEmployee = Person.IsEmployee,
                IsExternalLogonProvider = Person.IsExternalLogonProvider,
                IsPermittedToLogon = Person.IsPermittedToLogon,
                IsSalesperson = Person.IsSalesperson,
                IsSystemUser = Person.IsSystemUser,
                LogonName = Person.LogonName,
                PersonId = Person.PersonId,
                PhoneNumber = Person.PhoneNumber,
                Photo = Person.Photo,
                PreferredName = Person.PreferredName,
                SearchName = Person.SearchName,
                UserPreferences = Person.UserPreferences,
            };

        }
        public async Task<List<PersonResponse>> FiltrarAsync(string nombre, PaginationRequest pagination)
        {
            var h = await _repo.Filtrarpornombre(nombre, pagination);
            return h.Select(ToResponse).ToList();
        }
        public async Task<bool> ActualizarAsync(int id, UpdatePersonDto dto)
        {
            if (id <= 0)
            {
                return false;
            }
            if (dto == null)
            {
                return false;
            }
            var People = await _repo.GetForID(id);
            if (People == null)
            {
                return false;
            }
            byte[]? photoBytes = null;
            if (dto.Photo != null)
            {
                using (var ms = new MemoryStream())
                {
                    await dto.Photo.CopyToAsync(ms);
                    photoBytes = ms.ToArray();
                }
            }
            People.PhoneNumber = dto.PhoneNumber;
            People.Photo = photoBytes;
            People.FullName = dto.FullName;
            People.FaxNumber = dto.FaxNumber;
            People.EmailAddress = dto.EmailAddress;
            People.UserPreferences = dto.UserPreferences;
            People.PreferredName = dto.PreferredName;
            await _repo.Update(People);
            await _repo.Save();
            return true;
        }
        public async Task<PersonResponse> CrearAsync(CreatePersonRerquestDto dto)
        {
            if (dto == null)
            { return null; }
            var Existe = await _repo.GetAll(new PaginationRequest { PageNumber = 1, Pagesize = int.MaxValue });
            if (Existe.Any(c => c.FullName == dto.FullName))
            {
                throw new InvalidOperationException("Ya existe una Persona con ese nombre");
            }
            byte[]? photoBytes = null;
            if (dto.Photo != null)
            {
                using (var ms = new MemoryStream())
                {
                    await dto.Photo.CopyToAsync(ms);
                    photoBytes = ms.ToArray();
                }
            }
            var Person = new Person
            {
                FullName = dto.FullName,
                EmailAddress = dto.EmailAddress,
                FaxNumber = dto.FaxNumber,
                LogonName = dto.LogonName,
                Photo = photoBytes,
                PhoneNumber = dto.PhoneNumber,
                PreferredName = dto.PreferredName,
                UserPreferences = dto.UserPreferences,
                LastEditedBy = dto.LastEditedBy
            };
            await _repo.Add(Person);
            await _repo.Save();
            return new PersonResponse
            {
                UserPreferences = Person.UserPreferences,
                PreferredName = Person.PreferredName,
                Photo = Person.Photo,
                EmailAddress = Person.EmailAddress,
                FaxNumber = Person.FaxNumber,
                FullName = Person.FullName,
                LogonName = Person.LogonName,
                PhoneNumber = Person.PhoneNumber,
                SearchName = Person.SearchName,
                HashedPassword = Person.HashedPassword,
                IsEmployee = Person.IsEmployee,
                IsExternalLogonProvider = Person.IsExternalLogonProvider,
                IsPermittedToLogon = Person.IsPermittedToLogon,
                IsSalesperson = Person.IsSalesperson,
                IsSystemUser = Person.IsSystemUser,
            };



        }
    }
}
