using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("TransactionTypes", Schema = "Application")]
[Index("TransactionTypeName", Name = "UQ_Application_TransactionTypes_TransactionTypeName", IsUnique = true)]
public partial class TransactionType
{
    [Key]
    [Column("TransactionTypeID")]
    public int TransactionTypeId { get; set; }

    [StringLength(50)]
    public string TransactionTypeName { get; set; } = null!;

    public int LastEditedBy { get; set; }

    [InverseProperty("TransactionType")]
    public virtual ICollection<CustomerTransaction> CustomerTransactions { get; set; } = new List<CustomerTransaction>();

    [ForeignKey("LastEditedBy")]
    [InverseProperty("TransactionTypes")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("TransactionType")]
    public virtual ICollection<StockItemTransaction> StockItemTransactions { get; set; } = new List<StockItemTransaction>();

    [InverseProperty("TransactionType")]
    public virtual ICollection<SupplierTransaction> SupplierTransactions { get; set; } = new List<SupplierTransaction>();
}
