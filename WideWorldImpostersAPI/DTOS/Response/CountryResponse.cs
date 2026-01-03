using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WideWorldImpostersAPI.Models;

namespace WideWorldImpostersAPI.DTOS.Response
{
    public class CountryResponse
    {
        [Key]
        [Column("CountryID")]
        public int CountryId { get; set; }

        [StringLength(60)]
        public string CountryName { get; set; } = null!;

        [StringLength(60)]
        public string FormalName { get; set; } = null!;

        [StringLength(3)]
        public string? IsoAlpha3Code { get; set; }

        public int? IsoNumericCode { get; set; }

        [StringLength(20)]
        public string? CountryType { get; set; }

        public long? LatestRecordedPopulation { get; set; }

        [StringLength(30)]
        public string Continent { get; set; } = null!;

        [StringLength(30)]
        public string Region { get; set; } = null!;

        [StringLength(30)]
        public string Subregion { get; set; } = null!;

        public int LastEditedBy { get; set; }

    }
}
