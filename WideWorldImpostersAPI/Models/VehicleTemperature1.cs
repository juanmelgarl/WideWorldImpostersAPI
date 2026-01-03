using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Keyless]
public partial class VehicleTemperature1
{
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
}
