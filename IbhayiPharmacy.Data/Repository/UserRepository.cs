using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ISqlDataAccess _db;

        public UserRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<User?> Login(string username, string password)
        {

            IEnumerable<User> result = await _db.GetData<User, dynamic>("sp_Login", new { Username = username, Password = password });
            return result.FirstOrDefault();
        }
        public async Task SaveOTPAsync(string username, string otpCode, DateTime expiry)
        {
            await _db.SaveData("spUser_SaveOTP", new { Username = username, OTPCode = otpCode, OTPExpiry = expiry });
        }

        public async Task<User> VerifyOTPAsync(string username, string otp)
        {
            var result = await _db.GetData<User, dynamic>("spUser_VerifyOTP", new { Username = username, OTPCode = otp });
            return result.FirstOrDefault();
        }
        public async Task UpdatePasswordAsync(string username, string newPassword)
        {
            await _db.SaveData("spUser_UpdatePassword", new { Username = username, NewPassword = newPassword });
        }
        public async Task<User?> GetUserByEmail(string email)
        {
            var result = await _db.GetData<User, dynamic>("Customer.sp_GetUserByEmail", new { email });
            return result.FirstOrDefault();
        }

    }
}
