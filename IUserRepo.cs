using LuoliCommon.Entities;
using Refit;

namespace UserService
{
    public interface IUserRepo
    {
        Task<LuoliCommon.Entities.ApiResponse<bool>> Login(string userName, string password);
        Task<LuoliCommon.Entities.ApiResponse<string>> Register(string userName,  string phoneNum, bool genter);
        Task<LuoliCommon.Entities.ApiResponse<bool>> ChangePassword(string userName, string newPassword);

    }
}
