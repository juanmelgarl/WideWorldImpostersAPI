using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("BuyingGroups", Schema = "Sales")]
[Index("BuyingGroupName", Name = "UQ_Sales_BuyingGroups_BuyingGroupName", IsUnique = true)]
public partial class BuyingGroup
{
    [Key]
    [Column("BuyingGroupID")]
    public int BuyingGroupId { get; set; }

    [StringLength(50)]
    public string BuyingGroupName { get; set; } = null!;

    public int LastEditedBy { get; set; }

    [InverseProperty("BuyingGroup")]
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    [ForeignKey("LastEditedBy")]
    [InverseProperty("BuyingGroups")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("BuyingGroup")]
    public virtual ICollection<SpecialDeal> SpecialDeals { get; set; } = new List<SpecialDeal>();
}
