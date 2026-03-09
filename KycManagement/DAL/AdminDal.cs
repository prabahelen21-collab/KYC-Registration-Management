using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace KycManagement.DAL
{
    public class AdminDal
    {
        public bool Login(string username, string password)
        {
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_Admin_Login", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    return dr.Read(); // record true
                }
            }
        }
    }
}