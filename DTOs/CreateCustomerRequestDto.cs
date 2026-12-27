using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Api.DTOs
{
    public record CreateCustomerRequestDto(
        [Required] [MaxLength(100)] string Name, 
        [Required] [EmailAddress] [MaxLength(150)] string Email);
}
