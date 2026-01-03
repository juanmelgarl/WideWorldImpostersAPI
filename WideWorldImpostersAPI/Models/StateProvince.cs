using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("StateProvinces", Schema = "Application")]
[Index("CountryId", Name = "FK_Application_StateProvinces_CountryID")]
[Index("SalesTerritory", Name = "IX_Application_StateProvinces_SalesTerritory")]
[Index("StateProvinceName", Name = "UQ_Application_StateProvinces_StateProvinceName", IsUnique = true)]
public partial class StateProvince
{
    [Key]
    [Column("StateProvinceID")]
    public int StateProvinceId { get; set; }

    [StringLength(5)]
    public string StateProvinceCode { get; set; } = null!;

    [StringLength(50)]
    public string StateProvinceName { get; set; } = null!;

    [Column("CountryID")]
    public int CountryId { get; set; }

    [StringLength(50)]
    public string SalesTerritory { get; set; } = null!;

    public long? LatestRecordedPopulation { get; set; }

    public int LastEditedBy { get; set; }

    [InverseProperty("StateProvince")]
    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    [ForeignKey("CountryId")]
    [InverseProperty("StateProvinces")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("LastEditedBy")]
    [InverseProperty("StateProvinces")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;
}
