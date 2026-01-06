using System.ComponentModel.DataAnnotations;

namespace WideWorldImpostersAPI.DTOS.Response
{
    public class PersonResponse
    {
        public int PersonId { get; set; }

        [StringLength(50)]
        public string FullName { get; set; } = null!;

        [StringLength(50)]
        public string PreferredName { get; set; } = null!;

        [StringLength(101)]
        public string SearchName { get; set; } = null!;

        public bool IsPermittedToLogon { get; set; }

        [StringLength(50)]
        public string? LogonName { get; set; }

        public bool IsExternalLogonProvider { get; set; }

        public byte[]? HashedPassword { get; set; }

        public bool IsSystemUser { get; set; }

        public bool IsEmployee { get; set; }

        public bool IsSalesperson { get; set; }

        public string? UserPreferences { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(20)]
        public string? FaxNumber { get; set; }

        [StringLength(256)]
        public string? EmailAddress { get; set; }

        public byte[]? Photo { get; set; }

    }
}
