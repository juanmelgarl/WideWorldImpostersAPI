using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("Colors", Schema = "Warehouse")]
[Index("ColorName", Name = "UQ_Warehouse_Colors_ColorName", IsUnique = true)]
public partial class Color
{
    [Key]
    [Column("ColorID")]
    public int ColorId { get; set; }

    [StringLength(20)]
    public string ColorName { get; set; } = null!;

    public int LastEditedBy { get; set; }

    [ForeignKey("LastEditedBy")]
    [InverseProperty("Colors")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("Color")]
    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
