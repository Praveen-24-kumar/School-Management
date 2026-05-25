using Dapper;
using SchoolManagement.Models;
using System.Data;
using System.Data.SqlClient;
using static Microsoft.AspNetCore.Razor.Language.TagHelperMetadata;

namespace SchoolManagement
{
    public class LoginDAL
    {
        private readonly Common _common;

        public LoginDAL(Common common)
        {
            _common = common;
        }

        public UsersModel GetLogin(LoginModel model)
        {

            using (SqlConnection con = new SqlConnection(_common.getConnection()))
            {
                UsersModel user = null;
                var param = new DynamicParameters();
                //param.Add("@Id", model.Id);
                param.Add("@Username", model.Username);
                param.Add("@Password", model.Password);
             


                user = con.Query<UsersModel>("sp_UserLogin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                return user;
            }

        }


        //DAL
        //public UsersModel GetLogin(LoginModel model)
        //{
        //    using (SqlConnection con = new SqlConnection(_common.getConnection()))
        //    {
        //        var user = con.QueryFirstOrDefault<UsersModel>(
        //            "SELECT UserId, Name, Username, Password, PhoneNo,Role, IsActive  FROM Users WHERE Username=@Username AND Password=@Password",
        //            new { model.Username, model.Password });

        //        return user;
        //    }
        //}

        //public UsersModel GetLogin(LoginModel model)
        //{
        //    //List<UsersModel> usersModels = new List<UsersModel>();
        //    using (SqlConnection conn = new SqlConnection(_common.getConnection()))
        //    {
        //        var users = conn.Query<UsersModel>("GetAllUsers", commandType: CommandType.StoredProcedure).ToList();

        //        return users;
        //    }

        //   }







        // ✅ Check if Email Exists (Used for Forgot Password)
        public LoginModel GetUserByEmail(string username)
        {
            using (SqlConnection con = new SqlConnection(_common.getConnection()))
            {
                string query = "SELECT * FROM Users WHERE Username = @Username AND IsActive = 1";
                return con.QueryFirstOrDefault<LoginModel>(query, new { Username = username });
            }
        }
    }
}
