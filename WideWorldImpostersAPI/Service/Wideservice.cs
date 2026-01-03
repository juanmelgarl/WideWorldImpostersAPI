using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;
using WideWorldImpostersAPI.Repository;

namespace WideWorldImpostersAPI.Service
{
    public class Wideservice : IwidService
    {
        private readonly IwideworldRepository _repo;

        public Wideservice(IwideworldRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<CountryResponse>> Listar(PaginationRequest pagination)
        {

            var country = await _repo.GetAll(pagination);
            return country.Select(x => new CountryResponse
            {
                Continent = x.Continent,
                CountryId = x.CountryId,
                CountryName = x.CountryName,
                CountryType = x.CountryType,
                FormalName = x.CountryName,
                IsoAlpha3Code = x.IsoAlpha3Code,
                IsoNumericCode = x.IsoNumericCode,
                LastEditedBy = x.LastEditedBy,
                LatestRecordedPopulation = x.LatestRecordedPopulation,
                Region = x.Region,
                Subregion = x.Subregion

            }).ToList();

        }
        public async Task<CountryResponse?> Crear(CreateCountryRequest dto)
        {

            if (dto is null)
            {
                return null;
            }
            var existe = await _repo.GetAll(new PaginationRequest { PageNumber = 1, Pagesize = int.MaxValue });
           if (existe.Any(c => c.CountryName  == dto.CountryName))
            {
                throw new InvalidOperationException($"Ya existe un Pais con ese nombre");
            }
            
            var Country = new Country
            {
                Continent = dto.Continent,
                CountryName = dto.CountryName,
                FormalName = dto.FormalName,
                CountryType = dto.CountryType,
                IsoAlpha3Code = dto.IsoAlpha3Code,
                IsoNumericCode = dto.IsoNumericCode,
                LastEditedBy = dto.LastEditedBy,
                Region = dto.Region,
                Subregion = dto.Subregion,
             


            };
            await _repo.Add(Country);
            await _repo.Save();
           return new CountryResponse
            {
                Continent = Country.Continent,
                LastEditedBy = Country.LastEditedBy,
                CountryName = Country.CountryName,
                CountryType = Country.CountryType,
                FormalName = Country.FormalName,
                IsoAlpha3Code = Country.IsoAlpha3Code,
                IsoNumericCode = Country.IsoNumericCode,
                Region = Country.Region,
                Subregion = Country.Subregion,
                CountryId = Country.CountryId
            };


        }
        private CountryResponse ToResponse(Country c)
        {
            return new CountryResponse
            {
                CountryId = c.CountryId,
                CountryName = c.CountryName,
                Continent = c.Continent,
                CountryType = c.CountryType,
                FormalName = c.FormalName,
                IsoAlpha3Code = c.IsoAlpha3Code,
                IsoNumericCode = c.IsoNumericCode,
                LastEditedBy = c.LastEditedBy,
                Region = c.Region,
                Subregion = c.Subregion,
                LatestRecordedPopulation = c.LatestRecordedPopulation
            };
        }

        public async Task<List<CountryResponse>> Filtrar(string nonmbre,PaginationRequest pagination)
        {
             var Country =  await _repo.FiltrarNombre(nonmbre, pagination);
            return Country.Select(ToResponse).ToList();
         
        }
        public async Task<List<CountryResponse>> OrdenarDesc(PaginationRequest pagination)
        {
            var C = await _repo.OrdenarDesc(pagination);
            return C.Select(ToResponse).ToList();
        }
        public async Task<List<CountryResponse>> OrdenarASC(PaginationRequest pagination)
        {
            var c = await _repo.OrdenarASC(pagination);
            return c.Select(ToResponse).ToList();
        }
        public async Task<CountryResponse> GetforId(int id)
        {
            var Country = await _repo.GetforId(id);
            if (Country is null)
            {
                return null;
            }
            return new CountryResponse
            {

                Continent = Country.Continent,
                CountryId = Country.CountryId,
                CountryName = Country.CountryName,
                CountryType = Country.CountryType,
                FormalName = Country.FormalName,
                IsoAlpha3Code = Country.IsoAlpha3Code,
                IsoNumericCode = Country.IsoNumericCode,
                LastEditedBy = Country.LastEditedBy,
                LatestRecordedPopulation = Country.LatestRecordedPopulation,
                Region = Country.Region,
                Subregion = Country.Subregion
            };
        }
        public async Task<bool> ActualizarCountry(int id,UpdateRequestCountry dto)
        {
            if (id <= 0)
            {
                return false;
            }
            if (dto is null)
            {
                return false;
            }
            var Country = await _repo.GetforId(id);
            if (Country is null) { return false; }

            Country.Subregion = dto.Subregion;
            Country.IsoNumericCode = dto.IsoNumericCode;
            Country.Continent = dto.Continent;
            Country.CountryName = dto.CountryName;
            Country.CountryType = dto.CountryType;

            await _repo.Update(Country);
            await _repo.Save();
            return true;
        }
        public async Task<bool> Delete(int id)
        {
            if (id <= 0)
            {
                return false;

            }
            var Delete = await _repo.GetforId(id);
            if (Delete is null) { return false; }
          await  _repo.Delete(Delete);
           await  _repo.Save();
            return true;
        }
    }
}
