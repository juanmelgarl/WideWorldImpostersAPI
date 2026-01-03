using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WideWorldImpostersAPI.Models;

[Table("Customers", Schema = "Sales")]
[Index("AlternateContactPersonId", Name = "FK_Sales_Customers_AlternateContactPersonID")]
[Index("BuyingGroupId", Name = "FK_Sales_Customers_BuyingGroupID")]
[Index("CustomerCategoryId", Name = "FK_Sales_Customers_CustomerCategoryID")]
[Index("DeliveryCityId", Name = "FK_Sales_Customers_DeliveryCityID")]
[Index("DeliveryMethodId", Name = "FK_Sales_Customers_DeliveryMethodID")]
[Index("PostalCityId", Name = "FK_Sales_Customers_PostalCityID")]
[Index("PrimaryContactPersonId", Name = "FK_Sales_Customers_PrimaryContactPersonID")]
[Index("IsOnCreditHold", "CustomerId", "BillToCustomerId", Name = "IX_Sales_Customers_Perf_20160301_06")]
[Index("CustomerName", Name = "UQ_Sales_Customers_CustomerName", IsUnique = true)]
public partial class Customer
{
    [Key]
    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [StringLength(100)]
    public string CustomerName { get; set; } = null!;

    [Column("BillToCustomerID")]
    public int BillToCustomerId { get; set; }

    [Column("CustomerCategoryID")]
    public int CustomerCategoryId { get; set; }

    [Column("BuyingGroupID")]
    public int? BuyingGroupId { get; set; }

    [Column("PrimaryContactPersonID")]
    public int PrimaryContactPersonId { get; set; }

    [Column("AlternateContactPersonID")]
    public int? AlternateContactPersonId { get; set; }

    [Column("DeliveryMethodID")]
    public int DeliveryMethodId { get; set; }

    [Column("DeliveryCityID")]
    public int DeliveryCityId { get; set; }

    [Column("PostalCityID")]
    public int PostalCityId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CreditLimit { get; set; }

    public DateOnly AccountOpenedDate { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal StandardDiscountPercentage { get; set; }

    public bool IsStatementSent { get; set; }

    public bool IsOnCreditHold { get; set; }

    public int PaymentDays { get; set; }

    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(20)]
    public string FaxNumber { get; set; } = null!;

    [StringLength(5)]
    public string? DeliveryRun { get; set; }

    [StringLength(5)]
    public string? RunPosition { get; set; }

    [Column("WebsiteURL")]
    [StringLength(256)]
    public string WebsiteUrl { get; set; } = null!;

    [StringLength(60)]
    public string DeliveryAddressLine1 { get; set; } = null!;

    [StringLength(60)]
    public string? DeliveryAddressLine2 { get; set; }

    [StringLength(10)]
    public string DeliveryPostalCode { get; set; } = null!;

    [StringLength(60)]
    public string PostalAddressLine1 { get; set; } = null!;

    [StringLength(60)]
    public string? PostalAddressLine2 { get; set; }

    [StringLength(10)]
    public string PostalPostalCode { get; set; } = null!;

    public int LastEditedBy { get; set; }

    [ForeignKey("AlternateContactPersonId")]
    [InverseProperty("CustomerAlternateContactPeople")]
    public virtual Person? AlternateContactPerson { get; set; }

    [ForeignKey("BillToCustomerId")]
    [InverseProperty("InverseBillToCustomer")]
    public virtual Customer BillToCustomer { get; set; } = null!;

    [ForeignKey("BuyingGroupId")]
    [InverseProperty("Customers")]
    public virtual BuyingGroup? BuyingGroup { get; set; }

    [ForeignKey("CustomerCategoryId")]
    [InverseProperty("Customers")]
    public virtual CustomerCategory CustomerCategory { get; set; } = null!;

    [InverseProperty("Customer")]
    public virtual ICollection<CustomerTransaction> CustomerTransactions { get; set; } = new List<CustomerTransaction>();

    [ForeignKey("DeliveryCityId")]
    [InverseProperty("CustomerDeliveryCities")]
    public virtual City DeliveryCity { get; set; } = null!;

    [ForeignKey("DeliveryMethodId")]
    [InverseProperty("Customers")]
    public virtual DeliveryMethod DeliveryMethod { get; set; } = null!;

    [InverseProperty("BillToCustomer")]
    public virtual ICollection<Customer> InverseBillToCustomer { get; set; } = new List<Customer>();

    [InverseProperty("BillToCustomer")]
    public virtual ICollection<Invoice> InvoiceBillToCustomers { get; set; } = new List<Invoice>();

    [InverseProperty("Customer")]
    public virtual ICollection<Invoice> InvoiceCustomers { get; set; } = new List<Invoice>();

    [ForeignKey("LastEditedBy")]
    [InverseProperty("CustomerLastEditedByNavigations")]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    [InverseProperty("Customer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("PostalCityId")]
    [InverseProperty("CustomerPostalCities")]
    public virtual City PostalCity { get; set; } = null!;

    [ForeignKey("PrimaryContactPersonId")]
    [InverseProperty("CustomerPrimaryContactPeople")]
    public virtual Person PrimaryContactPerson { get; set; } = null!;

    [InverseProperty("Customer")]
    public virtual ICollection<SpecialDeal> SpecialDeals { get; set; } = new List<SpecialDeal>();

    [InverseProperty("Customer")]
    public virtual ICollection<StockItemTransaction> StockItemTransactions { get; set; } = new List<StockItemTransaction>();
}
