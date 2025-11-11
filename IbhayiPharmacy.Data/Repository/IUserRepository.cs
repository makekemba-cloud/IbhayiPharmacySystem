using IbhayiPharmacy.Data.Models;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IUserRepository
    {
        Task<User?> Login(string email, string password);
        Task SaveOTPAsync(string username, string otpCode, DateTime expiry);
        Task<User> VerifyOTPAsync(string username, string otp);

        Task UpdatePasswordAsync(string username, string newPassword);

        Task<User?> GetUserByEmail(string email);
    }
}