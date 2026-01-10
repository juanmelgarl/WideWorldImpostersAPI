using System.ComponentModel.DataAnnotations;

namespace WideWorldImpostersAPI.DTOS.Request
{
    public class CreatePersonRerquestDto
    {
      public string  FullName { get; set; }

        public string PreferredName { get; set; } = null!;
        public string? LogonName { get; set; }
        public string? UserPreferences { get; set; }
        public int? LastEditedBy { get; set; }

        public string? PhoneNumber { get; set; }

        public string? FaxNumber { get; set; }

        public string? EmailAddress { get; set; }

        public IFormFile Photo { get; set; }
    }
}
