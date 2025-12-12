using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Project
{
    public static class DatabaseConnection
    {
        // Method to get the SQL connection
        public static SqlConnection GetSqlConnection()
        {
            string connectionString = "Data Source=DESKTOP-133\\SQLEXPRESS;Initial Catalog=DataBase_of_the_Library;Integrated Security=True;";
            return new SqlConnection(connectionString);
        }
    }
}
