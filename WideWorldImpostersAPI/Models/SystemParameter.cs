using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("SystemParameters", Schema = "Application")]
[Index("DeliveryCityId", Name = "FK_Application_SystemParameters_DeliveryCityID")]
[Index("PostalCityId", Name = "FK_Application_SystemParameters_PostalCityID")]
public partial class SystemParameter
{
    [Key]
    [Column("SystemParameterID")]
    public int SystemParameterId { get; set; }

    [StringLength(60)]
    public string DeliveryAddressLine1 { get; set; } = null!;

    [StringLength(60)]
    public string? DeliveryAddressLine2 { get; set; }

    [Column("DeliveryCityID")]
    public int DeliveryCityId { get; set; }

    [StringLength(10)]
    public string DeliveryPostalCode { get; set; } = null!;

    [StringLength(60)]
    public string PostalAddressLine1 { get; set; } = null!;

    [StringLength(60)]
    public string? PostalAddressLine2 { get; set; }

    [Column("PostalCityID")]
    public int PostalCityId { get; set; }

    [StringLength(10)]
    public string PostalPostalCode { get; set; } = null!;

    public string ApplicationSettings { get; set; } = null!;

    public int LastEditedBy { get; set; }

    public DateTime LastEditedWhen { get; set; }

    [ForeignKey("DeliveryCityId")]
    [InverseProperty("SystemParameterDeliveryCities")]
    public virtual City DeliveryCity { get; set; } = null!;

    [ForeignKey("LastEditedBy")]
    [InverseProperty("SystemParameters")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [ForeignKey("PostalCityId")]
    [InverseProperty("SystemParameterPostalCities")]
    public virtual City PostalCity { get; set; } = null!;
}
