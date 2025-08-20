
namespace eCommerce.Core.DTO
{
    public record RegisterRequest(
        string? Email,
        string? Password,
        string? PersonName,
        GenderOptions Gender)
    {
        public RegisterRequest() : this(default, default, default, default)
        {
            // This constructor is used for deserialization or when no parameters are provided.
        }
    }
}
