using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("VehicleTemperatures", Schema = "Warehouse")]
public partial class VehicleTemperature
{
    [Key]
    [Column("VehicleTemperatureID")]
    public long VehicleTemperatureId { get; set; }

    [StringLength(20)]
    public string VehicleRegistration { get; set; } = null!;

    public int ChillerSensorNumber { get; set; }

    public DateTime RecordedWhen { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Temperature { get; set; }

    [StringLength(1000)]
    public string? FullSensorData { get; set; }

    public bool IsCompressed { get; set; }

    public byte[]? CompressedSensorData { get; set; }
}
