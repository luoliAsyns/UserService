using LuoliCommon.DTO.Coupon;
using LuoliCommon.Entities;
using LuoliCommon.Enums;
using LuoliDatabase.Entities;
using LuoliDatabase.Extensions;
using SqlSugar;
using System.ServiceModel.Channels;

namespace UserService
{
    public class SqlSugarUserService : IUserService
    {
        // 注入的依赖项
        private readonly LuoliCommon.Logger.ILogger _logger;
        private readonly SqlSugarClient _sqlClient;


        // 构造函数注入
        public SqlSugarUserService(LuoliCommon.Logger.ILogger logger, SqlSugarClient sqlClient)
        {
            _logger = logger;
            _sqlClient = sqlClient;
        }


        public async Task<ApiResponse<bool>> ChangePassword(string userName, string newPassword)
        {
            var result = new ApiResponse<bool>();
            result.code = EResponseCode.Fail;
            result.data = false;

            try
            {
                string key = $"UserService.{userName}";
                var entity = await RedisHelper.GetAsync<UserEntity>(key);

                if (entity is null)
                {
                    entity = await _sqlClient.Queryable<UserEntity>()
                        .Where(u => u.username == userName)
                        .FirstAsync();

                    if (entity is null)
                        return result;
                }

                entity.password = LuoliUtils.Decoder.SHA256(newPassword);

                await _sqlClient.BeginTranAsync();

                await _sqlClient.Updateable(entity).ExecuteCommandAsync();

                await RedisHelper.DelAsync(key);

                await _sqlClient.CommitTranAsync();


                result.code = EResponseCode.Success;
                result.data = true;

                return result;

            }
            catch (Exception ex)
            {
                await _sqlClient.RollbackTranAsync();

                result.msg = ex.Message;
                _logger.Error($"while SqlSugarUserService.ChangePassword with username:{userName}");
                _logger.Error(ex.Message);
            }

            return result;
        }

        public async Task<ApiResponse<bool>> Validate(string userName, string password)
        {
            var result = new ApiResponse<bool>();
            result.code = EResponseCode.Fail;
            result.data = false;

            try
            {
                string key = $"UserService.{userName}";
                var entity = await RedisHelper.GetAsync<UserEntity>(key);

                if(entity is null)
                {
                    entity = await _sqlClient.Queryable<UserEntity>()
                        .Where(u => u.username == userName )
                        .FirstAsync();

                    if (entity is null)
                        return result;

                    RedisHelper.SetAsync(key, entity, 3600);
                }

                var dto = entity.ToDTO();

                if(dto.Password.Equals( LuoliUtils.Decoder.SHA256(password), StringComparison.OrdinalIgnoreCase))
                {
                    result.code = EResponseCode.Success;
                    result.data = true;
                    result.msg = "登录成功";

                    return result;
                }
              
            }
            catch(Exception ex)
            {
                result.msg = ex.Message;
                _logger.Error($"while SqlSugarUserService.Login with username:{userName}");
                _logger.Error(ex.Message);
                return result;
            }
            result.msg = "密码错误";
            return result;
        }

        public async Task<ApiResponse<string>> Register(string userName, string phoneNum, bool gender)
        {
            string password = new Random().Next(100000, 999999).ToString();

            var result = new ApiResponse<string>();
            result.code = EResponseCode.Fail;
            result.data = string.Empty;

            try
            {
                var entity = new UserEntity
                {
                    username = userName,
                    password = LuoliUtils.Decoder.SHA256(password),
                    phone = phoneNum,
                    gender = gender,
                    create_time = DateTime.Now,
                    update_time = DateTime.Now
                };

                await _sqlClient.Insertable(entity).ExecuteCommandAsync();

                result.data = password;
                result.code = EResponseCode.Success;
                return result;
            }
            catch (Exception ex)
            {
                result.msg = ex.Message;

                _logger.Error($"while SqlSugarUserService.Register with username:{userName}, phoneNum:{phoneNum}");
                _logger.Error(ex.Message);
               
                 
            }
            return result;
        }
    }
}
