using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("StockItemHoldings", Schema = "Warehouse")]
public partial class StockItemHolding
{
    [Key]
    [Column("StockItemID")]
    public int StockItemId { get; set; }

    public int QuantityOnHand { get; set; }

    [StringLength(20)]
    public string BinLocation { get; set; } = null!;

    public int LastStocktakeQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal LastCostPrice { get; set; }

    public int ReorderLevel { get; set; }

    public int TargetStockLevel { get; set; }

    public int LastEditedBy { get; set; }

    public DateTime LastEditedWhen { get; set; }

    [ForeignKey("LastEditedBy")]
    [InverseProperty("StockItemHoldings")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [ForeignKey("StockItemId")]
    [InverseProperty("StockItemHolding")]
    public virtual StockItem StockItem { get; set; } = null!;
}
