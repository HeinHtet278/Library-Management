using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library_Management.Class;
using MySql.Data.MySqlClient;
using Library_Management.dbconnection;

namespace Library_Management.Repository
{
    public class BookIssueRepository
    {
        public int AddBookIssue(BookIssue bookIssue)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string query = @"
                INSERT INTO book_issues
                (memberId, bookId, issueDate, dueDate, contact, status)
                VALUES (@memberId, @bookId, @issueDate, @dueDate, @contact, @status);";

            using MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@memberId", bookIssue.MemberId);
            cmd.Parameters.AddWithValue("@bookId", bookIssue.BookId);
            cmd.Parameters.AddWithValue("@issueDate", bookIssue.IssueDate);
            cmd.Parameters.AddWithValue("@dueDate", bookIssue.DueDate);
            cmd.Parameters.AddWithValue("@contact", bookIssue.Contact);
            cmd.Parameters.AddWithValue("@status", bookIssue.Status);

            return cmd.ExecuteNonQuery();
        }

        // Get All Book Issues
        public DataTable GetAllBookIssues()
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string query = @"
                        SELECT 
            issueId, 
            members.fullName, 
            members.contact, 
            members.email, 
            books.title, 
            books.author, 
            book_issues.issueDate, 
            book_issues.dueDate, 
            book_issues.returnDate, 
            book_issues.status, 
            book_issues.bookId  -- Ensure bookId is included
        FROM book_issues
        JOIN members ON book_issues.memberId = members.memberId
        JOIN books ON book_issues.bookId = books.bookId
        ORDER BY issueId DESC;";

            using MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Update Book Issue
        public int UpdateBookIssue(BookIssue bookIssue)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string query = @"
                UPDATE book_issues
                SET memberId = @memberId, bookId = @bookId, issueDate = @issueDate, dueDate = @dueDate, 
                    returnDate = @returnDate, contact = @contact, status = @status
                WHERE issueId = @issueId;";

            using MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@memberId", bookIssue.MemberId);
            cmd.Parameters.AddWithValue("@bookId", bookIssue.BookId);
            cmd.Parameters.AddWithValue("@issueDate", bookIssue.IssueDate);
            cmd.Parameters.AddWithValue("@dueDate", bookIssue.DueDate);
            cmd.Parameters.AddWithValue("@returnDate", bookIssue.ReturnDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@contact", bookIssue.Contact);
            cmd.Parameters.AddWithValue("@status", bookIssue.Status);
            cmd.Parameters.AddWithValue("@issueId", bookIssue.IssueId);

            return cmd.ExecuteNonQuery();
        }

        // Delete Book Issue
        public int DeleteBookIssue(int issueId)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string query = "DELETE FROM book_issues WHERE issueId = @issueId;";
            using MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@issueId", issueId);

            return cmd.ExecuteNonQuery();
        }
    }
}
