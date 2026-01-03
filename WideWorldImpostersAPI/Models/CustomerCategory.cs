using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("CustomerCategories", Schema = "Sales")]
[Index("CustomerCategoryName", Name = "UQ_Sales_CustomerCategories_CustomerCategoryName", IsUnique = true)]
public partial class CustomerCategory
{
    [Key]
    [Column("CustomerCategoryID")]
    public int CustomerCategoryId { get; set; }

    [StringLength(50)]
    public string CustomerCategoryName { get; set; } = null!;

    public int LastEditedBy { get; set; }

    [InverseProperty("CustomerCategory")]
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    [ForeignKey("LastEditedBy")]
    [InverseProperty("CustomerCategories")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("CustomerCategory")]
    public virtual ICollection<SpecialDeal> SpecialDeals { get; set; } = new List<SpecialDeal>();
}
