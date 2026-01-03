using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("Countries", Schema = "Application")]
[Index("CountryName", Name = "UQ_Application_Countries_CountryName", IsUnique = true)]
[Index("FormalName", Name = "UQ_Application_Countries_FormalName", IsUnique = true)]
public partial class Country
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

    [ForeignKey("LastEditedBy")]
    [InverseProperty("Countries")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("Country")]
    public virtual ICollection<StateProvince> StateProvinces { get; set; } = new List<StateProvince>();
}
