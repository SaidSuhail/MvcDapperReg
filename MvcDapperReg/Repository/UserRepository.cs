using System.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using MvcDapperReg.DTOs;
using MvcDapperReg.Models;

namespace MvcDapperReg.Repository
{
    public class UserRepository:IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<string> RegisterUserAsync(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@FLAG", 1);
            parameters.Add("@UserName", user.UserName);
            parameters.Add("@Email", user.Email);
            parameters.Add("@Password", user.Password);
            
            await connection.ExecuteAsync("UserAdd", parameters, commandType:CommandType.StoredProcedure);
            return "User registered successfully";
            
        }

        public async Task<User> LoginUserAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();

            parameters.Add("@FLAG", 2);
            parameters.Add("@Email", email);

            try
            {
            var user =  await connection.QueryFirstOrDefaultAsync<User>("UserAdd", parameters, commandType: CommandType.StoredProcedure);
            return user;
            }
            catch(SqlException ex)
            {
                if(ex.Number == 51002)
                {
                    throw new Exception("Invalid Email Or Password", ex);
                }
                throw new Exception("An error occurred while logging in.", ex);
            }
        }
        public async Task<IEnumerable<UserDto.UserViewDto>> GetAllUsersAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var parameter = new DynamicParameters();
            parameter.Add("@FLAG", 3);
            return await connection.QueryAsync<UserDto.UserViewDto>("UserAdd", parameter, commandType: CommandType.StoredProcedure);
        }

    }
}
