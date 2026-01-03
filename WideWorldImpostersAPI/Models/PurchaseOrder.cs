using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("PurchaseOrders", Schema = "Purchasing")]
[Index("ContactPersonId", Name = "FK_Purchasing_PurchaseOrders_ContactPersonID")]
[Index("DeliveryMethodId", Name = "FK_Purchasing_PurchaseOrders_DeliveryMethodID")]
[Index("SupplierId", Name = "FK_Purchasing_PurchaseOrders_SupplierID")]
public partial class PurchaseOrder
{
    [Key]
    [Column("PurchaseOrderID")]
    public int PurchaseOrderId { get; set; }

    [Column("SupplierID")]
    public int SupplierId { get; set; }

    public DateOnly OrderDate { get; set; }

    [Column("DeliveryMethodID")]
    public int DeliveryMethodId { get; set; }

    [Column("ContactPersonID")]
    public int ContactPersonId { get; set; }

    public DateOnly? ExpectedDeliveryDate { get; set; }

    [StringLength(20)]
    public string? SupplierReference { get; set; }

    public bool IsOrderFinalized { get; set; }

    public string? Comments { get; set; }

    public string? InternalComments { get; set; }

    public int LastEditedBy { get; set; }

    public DateTime LastEditedWhen { get; set; }

    [ForeignKey("ContactPersonId")]
    [InverseProperty("PurchaseOrderContactPeople")]
    public virtual Person ContactPerson { get; set; } = null!;

    [ForeignKey("DeliveryMethodId")]
    [InverseProperty("PurchaseOrders")]
    public virtual DeliveryMethod DeliveryMethod { get; set; } = null!;

    [ForeignKey("LastEditedBy")]
    [InverseProperty("PurchaseOrderLastEditedByNavigations")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<PurchaseOrderLine> PurchaseOrderLines { get; set; } = new List<PurchaseOrderLine>();

    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<StockItemTransaction> StockItemTransactions { get; set; } = new List<StockItemTransaction>();

    [ForeignKey("SupplierId")]
    [InverseProperty("PurchaseOrders")]
    public virtual Supplier Supplier { get; set; } = null!;

    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<SupplierTransaction> SupplierTransactions { get; set; } = new List<SupplierTransaction>();
}
