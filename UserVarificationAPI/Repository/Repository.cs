using System.Data;
using System.Data.SqlClient;
using UserVarificationAPI.Model;

namespace UserVarificationAPI.Repository
{
    public class Repository : IRepository
    {
        private readonly string _Connectionstring;
        public Repository(IConfiguration configuration)
        {
            this._Connectionstring = configuration.GetConnectionString("DefaultConnection");
        }

        public User? GetUser(string UserName, string Password)
        {
            using var conn = new SqlConnection(_Connectionstring);
            using var cmd = new SqlCommand("sp_GetUser_Vandit", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    UserName = reader["UserName"].ToString()!,
                    Password = reader["Password"].ToString()!,
                    Role = reader["Role"].ToString()
                };
            }

            return null;
        }

        public IEnumerable<User> GetAllUser()
        {

            var UserList = new List<User>();

            using var conn = new SqlConnection(_Connectionstring);
            using var cmd = new SqlCommand("sp_GetAllUsers_vandit", conn);

            conn.Open();

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                UserList.Add(
                    new User { 
                        UserName = reader["UserName"].ToString(),
                        Password = reader["Password"].ToString(),
                        Role = reader["Role"].ToString(),
                    }
                );
            }
            return UserList;
        }
    }
}
