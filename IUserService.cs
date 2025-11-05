using LuoliCommon.Entities;

namespace UserService
{
    public interface IUserService
    {
        Task<ApiResponse<bool>> Validate(string userName, string password);

        Task<ApiResponse<string>> Register(string userName, string phoneNum, bool gender);
        Task<ApiResponse<bool>> ChangePassword(string userName, string newPassword);

    }
}
