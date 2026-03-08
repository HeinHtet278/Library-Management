using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Library_Management.dbconnection
{
    public class Dbconnection
    {
        public static MySqlConnection GetConnection()
        {
            string connString = "server=localhost;database=library_management_system;uid=root;pwd=";
            return new MySqlConnection(connString);
        }
    }
}
