using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Library_Management.dbconnection;
using Library_Management.Class;

namespace Library_Management.Repository
{
    public class MemberRepository
    {
        public DataTable GetAll()
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            // Fetching memberId, fullName, email, contact, address, imagePath, and createDate
            string sql = @"SELECT memberId, fullName, email, contact, address, imagePath, createDate
                   FROM members
                   ORDER BY memberId DESC;";

            using MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetMembersByKeyword(string keyword)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            // Modified SQL query to ensure memberId is selected along with other fields
            string sql = @"
        SELECT memberId, fullName, email, contact, address, imagePath, createDate
        FROM members
        WHERE fullName LIKE CONCAT('%', @keyword, '%') 
           OR email LIKE CONCAT('%', @keyword, '%')
        ORDER BY memberId DESC;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@keyword", keyword);

            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }


        public void Insert(Member m)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = @"INSERT INTO members(fullName, email, contact, address)
                           VALUES(@name, @email, @contact, @address);";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", m.FullName);
            cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(m.Email) ? (object)DBNull.Value : m.Email);
            cmd.Parameters.AddWithValue("@contact", string.IsNullOrWhiteSpace(m.Contact) ? (object)DBNull.Value : m.Contact);
            cmd.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(m.Address) ? (object)DBNull.Value : m.Address);

            cmd.ExecuteNonQuery();
        }

        public void Update(Member m)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = @"UPDATE members
                   SET fullName=@name,
                       email=@email,
                       contact=@contact,
                       address=@address,
                       imagePath=@imagePath
                   WHERE memberId=@id;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", m.FullName);
            cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(m.Email) ? (object)DBNull.Value : m.Email);
            cmd.Parameters.AddWithValue("@contact", string.IsNullOrWhiteSpace(m.Contact) ? (object)DBNull.Value : m.Contact);
            cmd.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(m.Address) ? (object)DBNull.Value : m.Address);
            cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrWhiteSpace(m.ImagePath) ? (object)DBNull.Value : m.ImagePath); // Ensure imagePath is passed correctly
            cmd.Parameters.AddWithValue("@id", m.MemberId);

            cmd.ExecuteNonQuery();
        }
        
        public void Delete(int memberId)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = "DELETE FROM members WHERE memberId=@id;";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", memberId);

            cmd.ExecuteNonQuery();
        }
    }
}
