using LuoliCommon.DTO.Coupon;
using LuoliCommon.DTO.User;
using LuoliCommon.Entities;
using LuoliCommon.Enums;
using LuoliCommon.Interfaces;
using MethodTimer;
using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers
{
    public class UserController : Controller, IUserService
    {
        private readonly LuoliCommon.Logger. ILogger _logger;
        private readonly IUserRepo _userRepo;

        public UserController(LuoliCommon.Logger.ILogger logger, IUserRepo userRepo)
        {
            _logger = logger;
            _userRepo = userRepo;
        }


        [Time]
        [HttpPost]
        [Route("api/user/login")]
        public async Task<ApiResponse<bool>> Login(
            [FromBody]LoginRequest re)
        {
            if (!ModelState.IsValid)
            {
                // 返回验证错误信息
                return new ApiResponse<bool>
                {
                    code =  EResponseCode.BadRequest,
                    msg = "参数验证失败",
                    data = false
                };
            }
            return await _userRepo.Login(re.UserName, re.Password);
        }


        [Time]
        [HttpPost]
        [Route("api/user/change-password")]
        public async Task<ApiResponse<bool>> ChangePassword(
           [FromBody]ChangePasswordRequest re)
        {
            if (!ModelState.IsValid)
            {
                return new ApiResponse<bool>
                {
                    code = EResponseCode.BadRequest,
                    msg = "参数验证失败",
                    data = false
                };
            }
            return await _userRepo.ChangePassword(re.UserName, re.Password);
        }

        [Time]
        [HttpPost]
        [Route("api/user/register")]
        public async Task<ApiResponse<string>> Register(
         [FromBody]RegisterRequest re)
        {
            if (!ModelState.IsValid)
            {
                return new ApiResponse<string>
                {
                    code = EResponseCode.BadRequest,
                    msg = "参数验证失败",
                    data = string.Empty
                };
            }
            return await _userRepo.Register(re.UserName, re.Phone, re.Gender);
        }
    }
}
