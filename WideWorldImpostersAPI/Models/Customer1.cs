using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Keyless]
public partial class Customer1
{
    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [StringLength(100)]
    public string CustomerName { get; set; } = null!;

    [StringLength(50)]
    public string? CustomerCategoryName { get; set; }

    [StringLength(50)]
    public string? PrimaryContact { get; set; }

    [StringLength(50)]
    public string? AlternateContact { get; set; }

    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(20)]
    public string FaxNumber { get; set; } = null!;

    [StringLength(50)]
    public string? BuyingGroupName { get; set; }

    [Column("WebsiteURL")]
    [StringLength(256)]
    public string WebsiteUrl { get; set; } = null!;

    [StringLength(50)]
    public string? DeliveryMethod { get; set; }

    [StringLength(50)]
    public string? CityName { get; set; }

    [StringLength(5)]
    public string? DeliveryRun { get; set; }

    [StringLength(5)]
    public string? RunPosition { get; set; }
}
