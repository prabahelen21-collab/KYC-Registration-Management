using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace KycManagement.DAL
{
    public class Db
    {
        public static SqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["KycCon"].ConnectionString;
            return new SqlConnection(cs);
        }

    }
}