using System.ComponentModel.DataAnnotations;

namespace WideWorldImpostersAPI.DTOS.Request
{
    public class CreateCountryRequest
    {
        public string CountryName { get; set; } = null!;

        [StringLength(60)]
        public string FormalName { get; set; } = null!;

        [StringLength(3)]
        public string? IsoAlpha3Code { get; set; }
        public string Subregion { get; set; } 
        public int? IsoNumericCode { get; set; }
        public int LastEditedBy { get; set; }

        [StringLength(20)]
        public string? CountryType { get; set; }
        public string Region { get; set; }
        [StringLength(40)]
        public string Continent { get; set; } = null!;

    }
}
