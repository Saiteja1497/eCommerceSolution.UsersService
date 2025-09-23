using eCommerce.Core.Entities;

namespace eCommerce.Core.RepositoryContracts
{
    public interface IUsersRepository
    {
        Task<ApplicationUser?> AddUser(ApplicationUser User);

        Task<ApplicationUser?> GetUserByEmailAndPassword(string? Email, string? Password);
        Task<ApplicationUser?> GetUserByUserID(Guid? userID);

    }
}
