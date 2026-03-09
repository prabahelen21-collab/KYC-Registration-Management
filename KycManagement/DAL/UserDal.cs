using KycManagement.DTO;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KycManagement.DAL
{
    public class UserDal
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["KycCon"].ConnectionString;

        // ✅ User Register
        // return: new UserId (success) OR -1 (email already exists)
        public int Register(UserRegisterDto dto)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_User_Register", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                cmd.Parameters.AddWithValue("@Email", dto.Email);
                cmd.Parameters.AddWithValue("@Password", dto.Password);

                con.Open();
                object result = cmd.ExecuteScalar();

                int id;
                int.TryParse(Convert.ToString(result), out id);
                return id; // -1 or new id
            }
        }

        // ✅ User Login
        // return: UserId if success, else 0
        public int Login(UserLoginDto dto, out string fullName)
        {
            fullName = null;

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_User_Login", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Email", dto.Email);
                cmd.Parameters.AddWithValue("@Password", dto.Password);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        fullName = Convert.ToString(dr["FullName"]);
                        return Convert.ToInt32(dr["UserId"]);
                    }
                }
            }

            return 0;
        }
    }
}