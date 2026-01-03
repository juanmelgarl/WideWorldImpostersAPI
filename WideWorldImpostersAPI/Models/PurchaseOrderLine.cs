using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("PurchaseOrderLines", Schema = "Purchasing")]
[Index("PackageTypeId", Name = "FK_Purchasing_PurchaseOrderLines_PackageTypeID")]
[Index("PurchaseOrderId", Name = "FK_Purchasing_PurchaseOrderLines_PurchaseOrderID")]
[Index("StockItemId", Name = "FK_Purchasing_PurchaseOrderLines_StockItemID")]
[Index("IsOrderLineFinalized", "StockItemId", Name = "IX_Purchasing_PurchaseOrderLines_Perf_20160301_4")]
public partial class PurchaseOrderLine
{
    [Key]
    [Column("PurchaseOrderLineID")]
    public int PurchaseOrderLineId { get; set; }

    [Column("PurchaseOrderID")]
    public int PurchaseOrderId { get; set; }

    [Column("StockItemID")]
    public int StockItemId { get; set; }

    public int OrderedOuters { get; set; }

    [StringLength(100)]
    public string Description { get; set; } = null!;

    public int ReceivedOuters { get; set; }

    [Column("PackageTypeID")]
    public int PackageTypeId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ExpectedUnitPricePerOuter { get; set; }

    public DateOnly? LastReceiptDate { get; set; }

    public bool IsOrderLineFinalized { get; set; }

    public int LastEditedBy { get; set; }

    public DateTime LastEditedWhen { get; set; }

    [ForeignKey("LastEditedBy")]
    [InverseProperty("PurchaseOrderLines")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [ForeignKey("PackageTypeId")]
    [InverseProperty("PurchaseOrderLines")]
    public virtual PackageType PackageType { get; set; } = null!;

    [ForeignKey("PurchaseOrderId")]
    [InverseProperty("PurchaseOrderLines")]
    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;

    [ForeignKey("StockItemId")]
    [InverseProperty("PurchaseOrderLines")]
    public virtual StockItem StockItem { get; set; } = null!;
}
