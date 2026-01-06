using System.ComponentModel.DataAnnotations;

namespace WideWorldImpostersAPI.DTOS.Request
{
    public class CreatePersonRerquestDto
    {
      public string  FullName { get; set; }

        [StringLength(50)]
        public string PreferredName { get; set; } = null!;
        public string? LogonName { get; set; }
        public string? UserPreferences { get; set; }
        public int? LastEditedBy { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(20)]
        public string? FaxNumber { get; set; }

        [StringLength(256)]
        public string? EmailAddress { get; set; }

        public IFormFile Photo { get; set; }
    }
}
