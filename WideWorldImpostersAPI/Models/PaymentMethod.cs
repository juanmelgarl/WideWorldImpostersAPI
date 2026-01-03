using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("PaymentMethods", Schema = "Application")]
[Index("PaymentMethodName", Name = "UQ_Application_PaymentMethods_PaymentMethodName", IsUnique = true)]
public partial class PaymentMethod
{
    [Key]
    [Column("PaymentMethodID")]
    public int PaymentMethodId { get; set; }

    [StringLength(50)]
    public string PaymentMethodName { get; set; } = null!;

    public int LastEditedBy { get; set; }

    [InverseProperty("PaymentMethod")]
    public virtual ICollection<CustomerTransaction> CustomerTransactions { get; set; } = new List<CustomerTransaction>();

    [ForeignKey("LastEditedBy")]
    [InverseProperty("PaymentMethods")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("PaymentMethod")]
    public virtual ICollection<SupplierTransaction> SupplierTransactions { get; set; } = new List<SupplierTransaction>();
}
